using System.Collections.Immutable;
using Humanizer;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Interfaces;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

/// <summary>
/// Specific errors for Stock Requisition operations
/// </summary>
public static class StockRequestError
{
    public static readonly ErrorDomain NotFound = new ErrorDomain(
        "StockRequestError.NotFound", "Requisição de estoque não encontrada.");

    public static readonly ErrorDomain SameLocation = new ErrorDomain(
        "StockRequestError.SameLocation", "O local de origem deve ser diferente do local de destino.");

    public static readonly ErrorDomain DifferentStore = new ErrorDomain(
        "StockRequestError.DifferentStore", "Os locais de origem e destino devem pertencer à mesma loja.");

    public static readonly ErrorDomain InsufficientStock = new ErrorDomain(
        "StockRequestError.InsufficientStock", "Saldo insuficiente no local de origem para um ou mais produtos.");

    public static readonly ErrorDomain InvalidQuantity = new ErrorDomain(
        "StockRequestError.InvalidQuantity", "A quantidade deve ser maior que zero.");
}

public class StockRequestService(
    IDbContextFactory<ApiContext> ContextFactory,
    ILogger<StockRequestService> Logger,
    ILoggerFactory LoggerFactory) : IService<StockRequestDTO>, IStockResquest
{
    public async Task<Either<StockRequestDTO, ErrorDomain>> CreateAsync(StockRequestDTO dto)
    {
        await using var _context = await ContextFactory.CreateDbContextAsync();
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            if (dto.OriginStockLocationId == dto.DestinationStockLocationId)
                return StockRequestError.SameLocation;

            var originLocation = await _context.StockLocation
                .Include(sl =>  sl != null ? sl.Store : null)
                .FirstOrDefaultAsync(sl => sl.Id == dto.OriginStockLocationId);

            var destinationLocation = await _context.StockLocation
                .Include(sl =>  sl != null ? sl.Store : null)
                .FirstOrDefaultAsync(sl => sl.Id == dto.DestinationStockLocationId);

            if (originLocation == null || destinationLocation == null)
                return StockRequestError.NotFound;

            if (originLocation.StoreId != destinationLocation.StoreId)
                return StockRequestError.DifferentStore;

            var model = StockRequest.DTOToModel(dto);

            foreach(var item in dto.Items)
            {
                var stockRequestItem = StockRequestItem.DTOToModel(item);
                model.Items.Add(stockRequestItem);
            }

            await _context.StockRequest.AddAsync(model);
            await _context.SaveChangesAsync();

            foreach(var item in dto.Items)
            {
                if (item.Quantity <= 0)
                    return StockRequestError.InvalidQuantity;

                var stock = await _context.Stock
                    .FirstOrDefaultAsync(s =>
                        s.ProductId == item.ProductId &&
                        s.StockLocationId == dto.OriginStockLocationId);

                var currentBalance = stock?.CurrentQuantity ?? 0;

                if (currentBalance < item.Quantity)
                {
                    Logger.LogWarning(
                        "Insufficient stock for product {ProductId} at location {LocationId}. Current: {Current}, Required: {Required}",
                        item.ProductId, dto.OriginStockLocationId, currentBalance, item.Quantity);
                    return StockRequestError.InsufficientStock;
                }

                var originFlow = new StockFlows
                {
                    StockProductId = item.ProductId,
                    StockLocationId = model.OriginStockLocationId,
                    FlowDate = DateTime.UtcNow,
                    Quantity = -item.Quantity,
                    FlowKind = FlowKind.Request,
                    UserId = model.UserId,
                    Doc = $"REQ-{model.ShortId}",
                };
                var destinationFlow = new StockFlows
                {
                    StockProductId = item.ProductId,
                    StockLocationId = model.DestinationStockLocationId,
                    FlowDate = DateTime.UtcNow,
                    Quantity = item.Quantity,
                    FlowKind = FlowKind.Request,
                    UserId = model.UserId,
                    Doc = $"REQ-{model.ShortId}",
                };

                var flows = new List<StockFlowsDTO>
                {
                    StockFlows.ModelToDTO(originFlow),
                    StockFlows.ModelToDTO(destinationFlow)
                };

                var flowsLogger = LoggerFactory.CreateLogger<StockFlowsService>();
                var flowsService = new StockFlowsService(ContextFactory, flowsLogger);
                var flowsResult = await flowsService.CreateManyAsync(flows);

                if (flowsResult.IsRight)
                {
                    await transaction.RollbackAsync();
                    return flowsResult.Match(
                        Left: _ => ErrorDomain.UnknownError,
                        Right: error => error
                    );
                }

                Logger.LogInformation(
                    "Stock requisition created successfully. Product: {ProductId}, Origin: {OriginId}, Destination: {DestId}, Quantity: {Quantity}",
                    item.ProductId, dto.OriginStockLocationId, dto.DestinationStockLocationId, item.Quantity);

            };

            await transaction.CommitAsync();
            return dto;
        }
        catch (DbUpdateException ex)
        {
            await transaction.RollbackAsync();
            Logger.LogError(ex, "Database error creating stock requisition: {dto}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Logger.LogError(ex, "Error creating stock requisition: {dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(StockRequestDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<StockRequestDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<StockRequestDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<StockRequestDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.StockRequest
                .Include(sr => sr.OriginStockLocation).ThenInclude(s => s!.Store)
                .Include(sr => sr.DestinationStockLocation).ThenInclude(s => s!.Store)
                .Include(sr => sr.Items)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(sr =>
                    sr.ShortId.ToString().Contains(filter.Search) ||
                    sr.UserId.Contains(filter.Search) ||
                    (sr.OriginStockLocation != null && sr.OriginStockLocation.Description != null && sr.OriginStockLocation.Description.Contains(filter.Search)) ||
                    (sr.DestinationStockLocation != null && sr.DestinationStockLocation.Description != null && sr.DestinationStockLocation.Description.Contains(filter.Search))
                );
            }

            return Left(query.Select(sr => StockRequest.ModelToDTO(sr)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable Stock Requisitions.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all Stock Requisitions");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<IQueryable<StockRequestDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Either<StockRequestDTO, ErrorDomain>> UpdateAsync(StockRequestDTO dto)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<bool, ErrorDomain>> RefoudAsync(StockRequestDTO dto)
    {
        using var _context = await ContextFactory.CreateDbContextAsync();
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var requestModel = await _context.StockRequest.FirstOrDefaultAsync(e => dto.Id == e.Id);
            List<StockFlowsDTO> flowsToRevert = [.. _context.StockFlows
                .AsNoTracking()
                .Where(e => e.Doc.Contains($"REQ-{dto.ShortId}"))
                .Select(e => new StockFlowsDTO()
                {
                    StockProductId = e.StockProductId,
                    StockLocationId = e.StockLocationId,
                    FlowDate = e.FlowDate,
                    Quantity = -e.Quantity,
                    FlowKind = e.FlowKind,
                    UserId = e.UserId,
                    Doc = e.Doc
                })];
                
            if (flowsToRevert is null || requestModel is null) return ErrorDomain.None;
            if (flowsToRevert.Count <= 0)
                return StockRequestError.NotFound;
        
            var flowsLogger = LoggerFactory.CreateLogger<StockFlowsService>();
            var flowsService = new StockFlowsService(ContextFactory, flowsLogger);
            var flowsResult = await flowsService.CreateManyAsync(flowsToRevert);

            if (flowsResult.IsRight)
            {
                await transaction.RollbackAsync();
                return flowsResult.Match(
                    Left: _ => ErrorDomain.UnknownError,
                    Right: error => error
                );
            }

            requestModel.RequestStatus = Status.REVERTED;
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error RefoudAsync-ing Stock Requisitions.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error  RefoudAsync-ing Stock Requisitions");
            return ErrorDomain.UnknownError;
        }
    }
}
