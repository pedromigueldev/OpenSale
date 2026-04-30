using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

/// <summary>
/// Specific errors for Stock Requisition operations
/// </summary>
public static class StockRequisitionError
{
    public static readonly Error NotFound = new Error(
        "StockRequisitionError.NotFound", "Requisição de estoque não encontrada.");

    public static readonly Error SameLocation = new Error(
        "StockRequisitionError.SameLocation", "O local de origem deve ser diferente do local de destino.");

    public static readonly Error DifferentStore = new Error(
        "StockRequisitionError.DifferentStore", "Os locais de origem e destino devem pertencer à mesma loja.");

    public static readonly Error InsufficientStock = new Error(
        "StockRequisitionError.InsufficientStock", "Saldo insuficiente no local de origem para um ou mais produtos.");

    public static readonly Error InvalidQuantity = new Error(
        "StockRequisitionError.InvalidQuantity", "A quantidade deve ser maior que zero.");
}

/// <summary>
/// Service for managing Stock Requisition entities
/// </summary>
public class StockRequisitionService(
    IDbContextFactory<ApiContext> ContextFactory,
    ILogger<StockRequisitionService> Logger,
    ILoggerFactory LoggerFactory) : IService<StockRequisitionDTO>
{
    public async Task<Either<StockRequisitionDTO, Error>> CreateAsync(StockRequisitionDTO dto)
    {
        await using var _context = await ContextFactory.CreateDbContextAsync();
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            if (dto.OriginStockLocationId == dto.DestinationStockLocationId)
                return StockRequisitionError.SameLocation;

            var originLocation = await _context.StockLocation
                .Include(sl =>  sl != null ? sl.Store : null)
                .FirstOrDefaultAsync(sl => sl.Id == dto.OriginStockLocationId);

            var destinationLocation = await _context.StockLocation
                .Include(sl =>  sl != null ? sl.Store : null)
                .FirstOrDefaultAsync(sl => sl.Id == dto.DestinationStockLocationId);

            if (originLocation == null || destinationLocation == null)
                return StockRequisitionError.NotFound;

            if (originLocation.StoreId != destinationLocation.StoreId)
                return StockRequisitionError.DifferentStore;

            if (dto.Quantity <= 0)
                return StockRequisitionError.InvalidQuantity;

            var stock = await _context.Stock
                .FirstOrDefaultAsync(s =>
                    s.ProductId == dto.ProductId &&
                    s.StockLocationId == dto.OriginStockLocationId);

            var currentBalance = stock?.CurrentQuantity ?? 0;

            if (currentBalance < dto.Quantity)
            {
                Logger.LogWarning(
                    "Insufficient stock for product {ProductId} at location {LocationId}. Current: {Current}, Required: {Required}",
                    dto.ProductId, dto.OriginStockLocationId, currentBalance, dto.Quantity);
                return StockRequisitionError.InsufficientStock;
            }

            var requisition = StockRequisition.DTOToModel(dto);
            requisition.RequisitionDate = dto.RequisitionDate ?? DateTime.UtcNow;

            _context.StockRequisition.Add(requisition);
            await _context.SaveChangesAsync();

            var originFlow = requisition.GenerateOriginFlow();
            var destinationFlow = requisition.GenerateDestinationFlow();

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
                    Left: _ => Error.UnknownError,
                    Right: error => error
                );
            }

            await transaction.CommitAsync();

            var product = await _context.Product.FindAsync(dto.ProductId);
            if (product != null)
                requisition.Product = product;

            requisition.OriginStockLocation = originLocation;
            requisition.DestinationStockLocation = destinationLocation;

            var resultDto = StockRequisition.ModelToDTO(requisition);

            Logger.LogInformation(
                "Stock requisition created successfully. Product: {ProductId}, Origin: {OriginId}, Destination: {DestId}, Quantity: {Quantity}",
                dto.ProductId, dto.OriginStockLocationId, dto.DestinationStockLocationId, dto.Quantity);

            return resultDto;
        }
        catch (DbUpdateException ex)
        {
            await transaction.RollbackAsync();
            Logger.LogError(ex, "Database error creating stock requisition: {dto}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Logger.LogError(ex, "Error creating stock requisition: {dto}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> DeleteAsync(StockRequisitionDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.StockRequisition.FindAsync(dto.Id);
            if (entity == null)
                return StockRequisitionError.NotFound;

            _context.StockRequisition.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting Stock Requisition {id}", dto.Id);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting Stock Requisition {id}", dto.Id);
            return Error.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<StockRequisitionDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.StockRequisition
                .Include(sr => sr.Product)
                .Include(sr => sr.OriginStockLocation)
                    .ThenInclude(sl =>  sl != null ? sl.Store : null)
                .Include(sr => sr.DestinationStockLocation)
                    .ThenInclude(sl =>  sl != null ? sl.Store : null)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                entity = entity.Where(sr =>
                    sr.ShortId.ToString().Contains(filter.Search) ||
                    (sr.Product != null && sr.Product.Description != null && sr.Product.Description.Contains(filter.Search)) ||
                    (sr.Observation != null && sr.Observation.Contains(filter.Search)) ||
                    (sr.OriginStockLocation != null && sr.OriginStockLocation.Description != null && sr.OriginStockLocation.Description.Contains(filter.Search)) ||
                    (sr.DestinationStockLocation != null && sr.DestinationStockLocation.Description != null && sr.DestinationStockLocation.Description.Contains(filter.Search))
                );
            }

            // Foreign key filtering
            entity = filter.HasFK switch
            {
                Filter<ProductDTO>(var Id) => entity.Where(sr => sr.ProductId == Id),
                Filter<StockLocationDTO>(var Id) => entity.Where(sr =>
                    sr.OriginStockLocationId == Id || sr.DestinationStockLocationId == Id),
                Filter<StoreDTO>(var Id) => entity.Where(sr =>
                    sr.OriginStockLocation != null && sr.OriginStockLocation.StoreId == Id ||
                    sr.DestinationStockLocation != null && sr.DestinationStockLocation.StoreId == Id),
                null => entity,
                _ => entity.Where((sr) => false)
            };

            return await entity
                .Select(sr => StockRequisition.ModelToDTO(sr))
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing Stock Requisitions.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all Stock Requisitions");
            return Error.UnknownError;
        }
    }

    public async Task<Either<StockRequisitionDTO, Error>> GetByIdAsync(int id)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.StockRequisition
                .Include(sr => sr.Product)
                .Include(sr => sr.OriginStockLocation)
                    .ThenInclude(sl =>  sl != null ? sl.Store : null!)
                .Include(sr => sr.DestinationStockLocation)
                    .ThenInclude(sl =>  sl != null ? sl.Store : null!)
                .Where(sr => sr.ShortId == id)
                .FirstOrDefaultAsync();

            if (entity is null)
                return StockRequisitionError.NotFound;

            return StockRequisition.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error retrieving Stock Requisition {id}", id);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving Stock Requisition {id}", id);
            return Error.UnknownError;
        }
    }

    public async Task<Either<IQueryable<StockRequisitionDTO>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.StockRequisition
                .Include(sr => sr.Product)
                .Include(sr => sr.OriginStockLocation)
                    .ThenInclude(sl => sl!.Store)
                .Include(sr => sr.OriginStockLocation)
                .Include(sr => sr.DestinationStockLocation)
                    .ThenInclude(sl => sl!.Store)
                .Include(sr => sr.DestinationStockLocation)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(sr =>
                    sr.ShortId.ToString().Contains(filter.Search) ||
                    (sr.Product != null && sr.Product.Description != null && sr.Product.Description.Contains(filter.Search)) ||
                    (sr.Observation != null && sr.Observation.Contains(filter.Search)) ||
                    (sr.OriginStockLocation != null && sr.OriginStockLocation.Description != null && sr.OriginStockLocation.Description.Contains(filter.Search)) ||
                    (sr.DestinationStockLocation != null && sr.DestinationStockLocation.Description != null && sr.DestinationStockLocation.Description.Contains(filter.Search))
                );
            }

            return Left(query.Select(sr => StockRequisition.ModelToDTO(sr)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable Stock Requisitions.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all Stock Requisitions");
            return Error.UnknownError;
        }
    }

    public async Task<Either<IQueryable<StockRequisitionDTO>, Error>> GetQueryableAsync()
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.StockRequisition
                .Include(sr => sr.Product)
                .Include(sr => sr.OriginStockLocation)
                    .ThenInclude(sl =>  sl != null ? sl.Store : null!)
                .Include(sr => sr.DestinationStockLocation)
                    .ThenInclude(sl =>  sl != null ? sl.Store : null!)
                .AsNoTracking()
                .AsQueryable();

            return Left(query.Select(sr => StockRequisition.ModelToDTO(sr)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable Stock Requisitions.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all Stock Requisitions");
            return Error.UnknownError;
        }
    }

    public async Task<Either<StockRequisitionDTO, Error>> UpdateAsync(StockRequisitionDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.StockRequisition.FindAsync(dto.Id);
            if (entity == null)
                return StockRequisitionError.NotFound;

            entity.SetFromDTO(dto);
            await _context.SaveChangesAsync();
            return StockRequisition.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating Stock Requisition {id}", dto.Id);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating Stock Requisition {id}", dto.Id);
            return Error.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<StockRequisitionDTO>, Error>> CreateManyAsync(IEnumerable<StockRequisitionDTO> dtos)
    {
        await using var _context = await ContextFactory.CreateDbContextAsync();
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var requisitionList = dtos.ToList();
            var results = new List<StockRequisitionDTO>();

            foreach (var dto in requisitionList)
            {
                if (dto.OriginStockLocationId == dto.DestinationStockLocationId)
                    return StockRequisitionError.SameLocation;

                var originLocation = await _context.StockLocation
                    .Include(sl => sl != null ? sl.Store : null)
                    .FirstOrDefaultAsync(sl => sl.Id == dto.OriginStockLocationId);

                var destinationLocation = await _context.StockLocation
                    .Include(sl => sl != null ? sl.Store : null)
                    .FirstOrDefaultAsync(sl => sl.Id == dto.DestinationStockLocationId);

                if (originLocation == null || destinationLocation == null)
                    return StockRequisitionError.NotFound;

                if (originLocation.StoreId != destinationLocation.StoreId)
                    return StockRequisitionError.DifferentStore;

                if (dto.Quantity <= 0)
                    return StockRequisitionError.InvalidQuantity;

                var stock = await _context.Stock
                    .FirstOrDefaultAsync(s =>
                        s.ProductId == dto.ProductId &&
                        s.StockLocationId == dto.OriginStockLocationId);

                var currentBalance = stock?.CurrentQuantity ?? 0;

                if (currentBalance < dto.Quantity)
                {
                    Logger.LogWarning(
                        "Insufficient stock for product {ProductId} at location {LocationId}. Current: {Current}, Required: {Required}",
                        dto.ProductId, dto.OriginStockLocationId, currentBalance, dto.Quantity);
                    return StockRequisitionError.InsufficientStock;
                }

                var requisition = StockRequisition.DTOToModel(dto);
                requisition.RequisitionDate = dto.RequisitionDate ?? DateTime.UtcNow;

                _context.StockRequisition.Add(requisition);
                await _context.SaveChangesAsync();

                var originFlow = requisition.GenerateOriginFlow();
                var destinationFlow = requisition.GenerateDestinationFlow();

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
                        Left: _ => Error.UnknownError,
                        Right: error => error
                    );
                }

                var product = await _context.Product.FindAsync(dto.ProductId);
                if (product != null)
                    requisition.Product = product;

                requisition.OriginStockLocation = originLocation;
                requisition.DestinationStockLocation = destinationLocation;

                var resultDto = StockRequisition.ModelToDTO(requisition);
                results.Add(resultDto);
            }

            await transaction.CommitAsync();

            Logger.LogInformation(
                "Batch stock requisitions created successfully. Count: {Count}",
                requisitionList.Count);

            return results;
        }
        catch (DbUpdateException ex)
        {
            await transaction.RollbackAsync();
            Logger.LogError(ex, "Database error creating batch stock requisitions");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Logger.LogError(ex, "Error creating batch stock requisitions");
            return Error.UnknownError;
        }
    }
}
