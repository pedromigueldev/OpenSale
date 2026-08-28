using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;
public class TabelaBPisCofinsService (IDbContextFactory<ApiContext> ContextFactory, ILogger<TabelaBPisCofinsService> Logger) : IService<TabelaBPisCofinsDTO>
{
    public async Task<Either<TabelaBPisCofinsDTO, Error>> CreateAsync(TabelaBPisCofinsDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.TabelaBPisCofins.AnyAsync(e => e.Codigo == dto.Codigo))
                return new Error("TabelaBPisCofinsService.CreateAsync", "Essa tributação já existe");
            
            var entity = TabelaBPisCofins.DTOToModel(dto);

            await _context.TabelaBPisCofins.AddAsync(entity);
            await _context.SaveChangesAsync();

            return dto;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating TabelaBPisCofins: {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating TabelaBPisCofins: {}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> DeleteAsync(TabelaBPisCofinsDTO dto)
    {
        try
        {
            using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.TabelaBPisCofins.FindAsync(dto.Codigo);
            if (entity == null)
                return new Error("TabelaBPisCofinsService.DeleteAsync", "Essa tributação já não existe");

            _context.TabelaBPisCofins.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting TabelaBPisCofins {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting TabelaBPisCofins {}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<TabelaBPisCofinsDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        try
        { 
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.TabelaBPisCofins
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                entity = entity.Where(c =>
                    c.Descricao != null && c.Descricao.Contains(filter.Search) 
                );
            }
            
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(TabelaBPisCofins), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(TabelaBPisCofins), property.Type);

                entity = (IQueryable<TabelaBPisCofins>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Select(c => TabelaBPisCofins.ModelToDTO(c))
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing TabelaBPisCofins.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all TabelaBPisCofins");
            return Error.UnknownError;
        }
    }

    public Task<Either<TabelaBPisCofinsDTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<TabelaBPisCofinsDTO>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.TabelaBPisCofins
                .AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim();
                query = query.Where(c => c.Descricao != null && c.Descricao.Trim().ToLower().Contains(search.ToLower()));
            }
            return Left(query.Select(c => TabelaBPisCofins.ModelToDTO(c)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable TabelaBPisCofinss.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all TabelaBPisCofinss");
            return Error.UnknownError;
        }
    }

    public Task<Either<IQueryable<TabelaBPisCofinsDTO>, Error>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<TabelaBPisCofinsDTO, Error>> UpdateAsync(TabelaBPisCofinsDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.TabelaBPisCofins
                .Where( e => e.Codigo == dto.Codigo).FirstAsync();

            if (entity == null)
                return new Error("TabelaBPisCofinsService.UpdateAsync", "Essa tributação já existe");

            entity.SetFromDTO(dto);

            await _context.SaveChangesAsync();

            return TabelaBPisCofins.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating TabelaBPisCofins {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating TabelaBPisCofins {}", dto);
            return Error.UnknownError;
        }
    }
}