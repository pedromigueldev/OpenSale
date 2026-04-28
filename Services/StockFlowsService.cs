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
            var flowEntity = StockFlows.DTOToModel(dto);

            _context.StockFlows.Add(flowEntity);
            await _context.SaveChangesAsync();

            var stock = await _context.Stock
                .FirstOrDefaultAsync(s => s.ProductId == dto.ProductId && s.StockLocationId == dto.StockLocationId);

            if (stock == null)
            {
                var productEntity = await _context.Product.FindAsync(dto.ProductId) ?? throw new ArgumentException($"Product with ID {dto.ProductId} not found");
                var locationEntity = await _context.StockLocation.FindAsync(dto.StockLocationId) ?? throw new ArgumentException($"StockLocation with ID {dto.StockLocationId} not found");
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

            var product = await _context.Product.FindAsync(dto.ProductId);
            var stockLocation = await _context.StockLocation.FindAsync(dto.StockLocationId);

            if (product != null)
                flowEntity.Product = product;
            if (stockLocation != null)
                flowEntity.StockLocation = stockLocation;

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
            var flowEntities = dtos.Select(StockFlows.DTOToModel).ToList();
            _context.StockFlows.AddRange(flowEntities);
            await _context.SaveChangesAsync();

            var stockUpdates = dtos
                .GroupBy(d => new { d.ProductId, d.StockLocationId })
                .Select(g => new
                {
                    g.Key.ProductId,
                    g.Key.StockLocationId,
                    QuantityDelta = g.Sum(d => d.Quantity),
                    LastFlowDate = g.Max(d => d.FlowDate ?? DateTime.UtcNow)
                });

            foreach (var update in stockUpdates)
            {
                var stock = await _context.Stock
                    .FirstOrDefaultAsync(s => s.ProductId == update.ProductId && s.StockLocationId == update.StockLocationId);

                if (stock == null)
                {
                    var productEntity = await _context.Product.FindAsync(update.ProductId) ?? throw new ArgumentException($"Product with ID {update.ProductId} not found. Cannot save flow.");
                    var locationEntity = await _context.StockLocation.FindAsync(update.StockLocationId) ?? throw new ArgumentException($"StockLocation with ID {update.StockLocationId} not found. Cannot save flow.");
                    stock = new Stock
                    {
                        Product = productEntity,
                        StockLocation = locationEntity,
                        CurrentQuantity = update.QuantityDelta,
                        LastFlowDate = update.LastFlowDate
                    };
                    _context.Stock.Add(stock);
                }
                else
                {
                    stock.CurrentQuantity += update.QuantityDelta;
                    stock.LastFlowDate = update.LastFlowDate;
                }
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            var productIds = flowEntities.Select(f => f.ProductId).Distinct().ToList();
            var locationIds = flowEntities.Select(f => f.StockLocationId).Distinct().ToList();

            var products = await _context.Product
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, p => p);

            var locations = await _context.StockLocation
                .Where(l => locationIds.Contains(l.Id))
                .ToDictionaryAsync(l => l.Id, l => l);

            foreach (var flow in flowEntities)
            {
                if (products.TryGetValue(flow.ProductId, out var product))
                    flow.Product = product;
                if (locations.TryGetValue(flow.StockLocationId, out var location))
                    flow.StockLocation = location;
            }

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
                .Include(s => s.Product)
                .Include(s => s.StockLocation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    c.Product.Description.Trim().ToLower().Contains(filter.Search.Trim().ToLower()) ||
                    (c.StockLocation != null && c.StockLocation.Description.Trim().Contains(filter.Search.Trim(), StringComparison.CurrentCultureIgnoreCase))
                );
            }
            return Left(query.Select(c => StockFlows.ModelToDTO(c)));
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
