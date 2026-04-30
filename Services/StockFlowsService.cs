using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

/// <summary>
/// Specific errors for StockFlows operations
/// </summary>
public static class StockFlowsError
{
    public static readonly Error NotFound = new Error(
        "StockFlowsError.NotFound", "Entidade inexistente");
}

/// <summary>
/// Service for managing StockFlows entities
/// </summary>
public class StockFlowsService(IDbContextFactory<ApiContext> ContextFactory, ILogger<StockFlowsService> Logger) : IService<StockFlowsDTO>
{
    public async Task<Either<StockFlowsDTO, Error>> CreateAsync(StockFlowsDTO dto)
    {
        await using var _context = await ContextFactory.CreateDbContextAsync();
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            if (dto.StockDTO is null)
                throw new ArgumentException("StockDTO is required");

            var flowEntity = StockFlows.DTOToModel(dto);

            _context.StockFlows.Add(flowEntity);
            await _context.SaveChangesAsync();

            var stock = await _context.Stock
                .FirstOrDefaultAsync(s => s.ProductId == dto.StockDTO.ProductId && s.StockLocationId == dto.StockDTO.StockLocationId);

            if (stock == null)
            {
                var productEntity = await _context.Product.FindAsync(dto.StockDTO.ProductId) ?? throw new ArgumentException($"Product with ID {dto.StockDTO.ProductId} not found");
                var locationEntity = await _context.StockLocation.FindAsync(dto.StockDTO.StockLocationId) ?? throw new ArgumentException($"StockLocation with ID {dto.StockDTO.StockLocationId} not found");
                stock = new Stock
                {
                    Product = productEntity,
                    StockLocation = locationEntity,
                    CurrentQuantity = dto.Quantity,
                    LastFlowDate = dto.FlowDate ?? DateTime.UtcNow
                };
                _context.Stock.Add(stock);
            }
            else
            {
                stock.CurrentQuantity += dto.Quantity;
                stock.LastFlowDate = dto.FlowDate ?? DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            // Reload the flow entity with the Stock navigation
            await _context.Entry(flowEntity).Reference(f => f.Stock).LoadAsync();

            return StockFlows.ModelToDTO(flowEntity);
        }
        catch (DbUpdateException ex)
        {
            await transaction.RollbackAsync();
            Logger.LogError(ex, "Database error creating stock flow: {dto}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Logger.LogError(ex, "Error creating stock flow: {dto}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<StockFlowsDTO>, Error>> CreateManyAsync(IEnumerable<StockFlowsDTO> dtos)
    {
        await using var _context = await ContextFactory.CreateDbContextAsync();
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var stockUpdates = dtos
                .GroupBy(d => new { d.StockProductId, d.StockLocationId })
                .Select(g => new
                {
                    g.Key.StockProductId,
                    g.Key.StockLocationId,
                    QuantityDelta = g.Sum(d => d.Quantity),
                    LastFlowDate = g.Max(d => d.FlowDate ?? DateTime.UtcNow)
                })
                .ToList();

            stockUpdates.ForEach(async update =>
            { 
                var stock = await _context.Stock
                    .FirstOrDefaultAsync(s => s.ProductId == update.StockProductId && s.StockLocationId == update.StockLocationId);

                if (stock == null)
                {
                    var productEntity = await _context.Product.FindAsync(update.StockProductId) ?? throw new ArgumentException($"Product with ID {update.StockProductId} not found. Cannot save flow.");
                    var locationEntity = await _context.StockLocation.FindAsync(update.StockLocationId) ?? throw new ArgumentException($"StockLocation with ID {update.StockLocationId} not found. Cannot save flow.");

                    stock = new Stock
                    {
                        Product = productEntity,
                        StockLocation = locationEntity,
                        CurrentQuantity = 0,
                        LastFlowDate = update.LastFlowDate
                    };
                    _context.Stock.Add(stock);
                }
            });

            await _context.SaveChangesAsync();

            var flowEntities = dtos.Select(StockFlows.DTOToModel).ToList();
            _context.StockFlows.AddRange(flowEntities);
            await _context.SaveChangesAsync();

            stockUpdates.ForEach(async update =>
            {
               var stock = await _context.Stock
                    .FirstOrDefaultAsync(s => s.ProductId == update.StockProductId && s.StockLocationId == update.StockLocationId);

                if (stock != null)
                {
                    stock.CurrentQuantity += update.QuantityDelta;
                    stock.LastFlowDate = update.LastFlowDate;
                } 
            });

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            flowEntities.ForEach(async flow => await _context.Entry(flow).Reference(f => f.Stock).LoadAsync());
            return Left(flowEntities.Select(StockFlows.ModelToDTO));
        }
        catch (DbUpdateException ex)
        {
            await transaction.RollbackAsync();
            Logger.LogError(ex, "Database error creating stock flows");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Logger.LogError(ex, "Error creating stock flows");
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> DeleteAsync(StockFlowsDTO dto)
    {
        throw new InvalidOperationException("Não é possivela deletar movimentações de estoque...");
        // try
        // {
        //     await using var _context = await ContextFactory.CreateDbContextAsync();
        //     var entity = await _context.StockFlows.FirstOrDefaultAsync((a) => a.Id == dto.Id);
        //     if (entity == null)
        //         return false;

        //     _context.StockFlows.Remove(entity);
        //     await _context.SaveChangesAsync();
        //     return true;
        // }
        // catch (DbUpdateException ex)
        // {
        //     Logger.LogError(ex, "Database error deleting StockFlows {}", dto);
        //     return Error.DataBaseError;
        // }
        // catch (Exception ex)
        // {
        //     Logger.LogError(ex, "Error deleting StockFlows {}", dto);
        //     return Error.UnknownError;
        // }
    }

    public Task<Either<IEnumerable<StockFlowsDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<StockFlowsDTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<StockFlowsDTO>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.StockFlows
                .AsNoTracking()
                .Include(e => e.Stock)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search)
                );
            }

            var dtoQuery = query.AsEnumerable().Select(c => StockFlows.ModelToDTO(c)).AsQueryable();
            return Left(dtoQuery);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable stock flows.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all stock flows");
            return Error.UnknownError;
        }
    }

    public Task<Either<IQueryable<StockFlowsDTO>, Error>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<StockFlowsDTO, Error>> UpdateAsync(StockFlowsDTO dto)
    {
        throw new InvalidOperationException("Não é possivela alterar movimentações de estoque...");
        // try
        // {
        //     await using var _context = await ContextFactory.CreateDbContextAsync();
        //     var entity = await _context.StockFlows.Include(p => p.Product).Include(p => p.StockLocation).FirstOrDefaultAsync((a) => a.Id == dto.Id);
        //     if (entity == null)
        //         return StockFlowsError.NotFound;

        //     entity.SetFromDTO(dto);
        //     await _context.SaveChangesAsync();
        //     return StockFlows.ModelToDTO(entity);
        // }
        // catch (DbUpdateException ex)
        // {
        //     Logger.LogError(ex, "Database error updating StockFlows {}", dto);
        //     return Error.DataBaseError;
        // }
        // catch (Exception ex)
        // {
        //     Logger.LogError(ex, "Error updating StockFlows {}", dto);
        //     return Error.UnknownError;
        // }
    }
}
