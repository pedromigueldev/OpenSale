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
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            var entity = StockFlows.DTOToModel(dto);

            _context.StockFlows.Add(entity);
            await _context.SaveChangesAsync();

            return StockFlows.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating stock flow: {dto}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating stock flow: {dto}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> DeleteAsync(StockFlowsDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.StockFlows.Include(p => p.Product).Include(p => p.StockLocation).FirstOrDefaultAsync((a) => a.Id == dto.Id);
            if (entity == null)
                return false;

            _context.StockFlows.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting StockFlows {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting StockFlows {}", dto);
            return Error.UnknownError;
        }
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
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.StockFlows.Include(p => p.Product).Include(p => p.StockLocation).FirstOrDefaultAsync((a) => a.Id == dto.Id);
            if (entity == null)
                return StockFlowsError.NotFound;

            entity.SetFromDTO(dto);
            await _context.SaveChangesAsync();
            return StockFlows.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating StockFlows {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating StockFlows {}", dto);
            return Error.UnknownError;
        }
    }
}
