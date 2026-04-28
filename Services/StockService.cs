using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

/// <summary>
/// Specific errors for Stock operations
/// </summary>
public static class StockError
{
    public static readonly Error StockExists = new Error(
        "StockError.SameEntity", "Local de estoque já cadastrado.");

    public static readonly Error NotFound = new Error(
        "StockError.NotFound", "Entidade inexistente");
}

/// <summary>
/// Service for managing Stock entities
/// </summary>
public class StockService(IDbContextFactory<ApiContext> ContextFactory, ILogger<StockService> Logger) : IService<StockLocationDTO>
{
    public async Task<Either<StockLocationDTO, Error>> CreateAsync(StockLocationDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.StockLocation.AnyAsync(e => e.Description.Trim().ToLower().Equals(dto.Description.Trim().ToLower())))
                return StockError.StockExists;

            var entity = StockLocation.DTOToModel(dto);

            _context.StockLocation.Add(entity);
            await _context.SaveChangesAsync();

            return dto;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating stock: {dto}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating stock: {dto}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> DeleteAsync(StockLocationDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.StockLocation.FindAsync(dto.Id);
            if (entity == null)
                return false;

            _context.StockLocation.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting Stock {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting Stock {}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<StockLocationDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.StockLocation
                .Include(s => s.Store)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                entity = entity.Where(s =>
                    s.ShortId.ToString().Contains(filter.Search) ||
                    (s.Description != null && s.Description.Contains(filter.Search))
                );
            }

            entity = filter.HasFK is not null ? filter.HasFK switch
            {
                Filter<StoreDTO>(var Id) => entity.Where(p => p.StoreId == Id),
                _ => entity.Where((p) => false)
            } : entity;

            return await entity
                .Select(s => StockLocation.ModelToDTO(s))
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing Stock.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all Stock");
            return Error.UnknownError;
        }
    }

    public async Task<Either<StockLocationDTO, Error>> GetByIdAsync(int Id)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.StockLocation.Where(e => e.ShortId == Id)
                .Include(s => s.Store)
                .FirstOrDefaultAsync();

            if (entity is null)
                return StockError.NotFound;

            return StockLocation.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning Stock of Id {Id}", Id);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving Stock of Id {Id}", Id);
            return Error.UnknownError;
        }
    }

    public async Task<Either<IQueryable<StockLocationDTO>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.StockLocation.AsNoTracking().Include(s => s.Store).AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    (c.Description != null && c.Description.Trim().ToLower().Contains(filter.Search.Trim().ToLower()))
                );
            }
            return Left(query.Select(c => StockLocation.ModelToDTO(c)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable stocks.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all stocks");
            return Error.UnknownError;
        }
    }

    public Task<Either<IQueryable<StockLocationDTO>, Error>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<StockLocationDTO, Error>> UpdateAsync(StockLocationDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.StockLocation.FindAsync(dto.Id);
            if (entity == null)
                return StockError.NotFound;

            entity.SetFromDTO(dto);
            await _context.SaveChangesAsync();
            return StockLocation.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating Stock {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating Stock {}", dto);
            return Error.UnknownError;
        }
    }
}
