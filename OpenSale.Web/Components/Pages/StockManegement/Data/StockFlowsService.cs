using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

/// <summary>
/// Specific errors for StockFlows operations
/// </summary>
public static class StockFlowsError
{
    public static readonly ErrorDomain NotFound = new ErrorDomain(
        "StockFlowsError.NotFound", "Entidade inexistente");
}

/// <summary>
/// Service for managing StockFlows entities
/// </summary>
public class StockFlowsService(IDbContextFactory<ApiContext> ContextFactory, ILogger<StockFlowsService> Logger) : IService<StockFlowsDTO>
{
    public async Task<Either<StockFlowsDTO, ErrorDomain>> CreateAsync(StockFlowsDTO dto)
    {
        var res = await CreateManyAsync([dto]);

        return res.Match<Either<StockFlowsDTO, ErrorDomain>>(
            s => s.FirstOrDefault()!,
            e => e
        );
    }

    public async Task<Either<IEnumerable<StockFlowsDTO>, ErrorDomain>> CreateManyAsync(IEnumerable<StockFlowsDTO> dtos)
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

            foreach (var update in stockUpdates)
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
                    await _context.Stock.AddAsync(stock);
                }
            }

            await _context.SaveChangesAsync();

            var flowEntities = dtos.Select(StockFlows.DTOToModel).ToList();
            _context.StockFlows.AddRange(flowEntities);
            await _context.SaveChangesAsync();

            foreach (var update in stockUpdates)
            {
                var stock = await _context.Stock
                    .FirstOrDefaultAsync(s => s.ProductId == update.StockProductId && s.StockLocationId == update.StockLocationId);

                if (stock != null)
                {
                    stock.CurrentQuantity += update.QuantityDelta;
                    stock.LastFlowDate = update.LastFlowDate;
                }
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            flowEntities.ForEach(async flow => await _context.Entry(flow).Reference(f => f.Stock).LoadAsync());
            return Left(flowEntities.Select(StockFlows.ModelToDTO));
        }
        catch (DbUpdateException ex)
        {
            await transaction.RollbackAsync();
            Logger.LogError(ex, "Database error creating stock flows");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Logger.LogError(ex, "Error creating stock flows");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(StockFlowsDTO dto) => throw new InvalidOperationException("Não é possivel deletar movimentações de estoque...");

    public Task<Either<IEnumerable<StockFlowsDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter) => throw new NotImplementedException();

    public Task<Either<StockFlowsDTO, ErrorDomain>> GetByIdAsync(int id) => throw new NotImplementedException();

    public async Task<Either<IQueryable<StockFlowsDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all stock flows");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<IQueryable<StockFlowsDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<StockFlowsDTO, ErrorDomain>> UpdateAsync(StockFlowsDTO dto) => throw new InvalidOperationException("Não é possivel alterar movimentações de estoque...");
}
