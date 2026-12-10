using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;
public class TabelaBPisCofinsService (IDbContextFactory<ApiContext> ContextFactory, ILogger<TabelaBPisCofinsService> Logger) : IService<TabelaBPisCofinsDTO>
{
    public async Task<Either<TabelaBPisCofinsDTO, ErrorDomain>> CreateAsync(TabelaBPisCofinsDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.TabelaBPisCofins.AnyAsync(e => e.Codigo == dto.Codigo))
                return new ErrorDomain("TabelaBPisCofinsService.CreateAsync", "Essa tributação já existe");
            
            var entity = TabelaBPisCofins.DTOToModel(dto);

            await _context.TabelaBPisCofins.AddAsync(entity);
            await _context.SaveChangesAsync();

            return dto;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating TabelaBPisCofins: {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating TabelaBPisCofins: {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(TabelaBPisCofinsDTO dto)
    {
        try
        {
            using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.TabelaBPisCofins.FindAsync(dto.Codigo);
            if (entity == null)
                return new ErrorDomain("TabelaBPisCofinsService.DeleteAsync", "Essa tributação já não existe");

            _context.TabelaBPisCofins.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting TabelaBPisCofins {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting TabelaBPisCofins {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<TabelaBPisCofinsDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all TabelaBPisCofins");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<TabelaBPisCofinsDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<TabelaBPisCofinsDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all TabelaBPisCofinss");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<IQueryable<TabelaBPisCofinsDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<TabelaBPisCofinsDTO, ErrorDomain>> UpdateAsync(TabelaBPisCofinsDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.TabelaBPisCofins
                .Where( e => e.Codigo == dto.Codigo).FirstAsync();

            if (entity == null)
                return new ErrorDomain("TabelaBPisCofinsService.UpdateAsync", "Essa tributação já existe");

            entity.SetFromDTO(dto);

            await _context.SaveChangesAsync();

            return TabelaBPisCofins.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating TabelaBPisCofins {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating TabelaBPisCofins {}", dto);
            return ErrorDomain.UnknownError;
        }
    }
}