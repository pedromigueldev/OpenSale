using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenSale.Web.Components.Pages.Store.Data;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Extensions;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;
public static class StockError
{
    public static readonly ErrorDomain StockExists = new ErrorDomain(
        "StockError.SameEntity", "Local de estoque já cadastrado.");

    public static readonly ErrorDomain NotFound = new ErrorDomain(
        "StockError.NotFound", "Entidade inexistente");
}
public class StockLocationService(IDbContextFactory<ApiContext> ContextFactory, ILogger<StockLocationService> Logger) : IService<StockLocationDTO>
{
    public async Task<Either<StockLocationDTO, ErrorDomain>> CreateAsync(StockLocationDTO dto)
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating stock: {dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(StockLocationDTO dto)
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting Stock {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<StockLocationDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.StockLocation
                .Include(s => s.Store)
                // .Include(s => s.StockFlows)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                entity = entity.Where(s =>
                    s.ShortId.ToString().Contains(filter.Search) ||
                    (s.Description != null && s.Description.Contains(filter.Search))
                );
            }

            if (!filter.HasFKs.IsNullOrEmpty())
            {
                entity = entity.HasFks(filter.HasFKs, e => e switch
                    {
                        Filter<StoreDTO>(var Id) => ("StoreId", Id),
                        _ => throw new InvalidCastException()
                    });
            }

            var res = await entity
                .Select(s => StockLocation.ModelToDTO(s))
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
            return res;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing Stock.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all Stock");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<StockLocationDTO, ErrorDomain>> GetByIdAsync(int Id)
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving Stock of Id {Id}", Id);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IQueryable<StockLocationDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all stocks");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<IQueryable<StockLocationDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<StockLocationDTO, ErrorDomain>> UpdateAsync(StockLocationDTO dto)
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating Stock {}", dto);
            return ErrorDomain.UnknownError;
        }
    }
}
