
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public class TableAService(IDbContextFactory<ApiContext> ContextFactory, ILogger<TableAService> Logger) : IService<TableADTO>
{
    public Task<Either<TableADTO, ErrorDomain>> CreateAsync(TableADTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(TableADTO dto)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<TableADTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        try
        { 
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.TableA.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim();

                entity = entity.Where(c =>
                    EF.Functions.ILike(c.Description, $"%{search}%") ||
                    EF.Functions.ILike(c.ShortId.ToString(),  $"%{search}%") ||
                    EF.Functions.ILike(c.Id.ToString(),  $"{search}%")
                );
            }
            
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(TableA), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(TableA), property.Type);

                entity = (IQueryable<TableA>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Select(c => TableA.ModelToDTO(c))
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing tableA.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all tableA");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<TableADTO, ErrorDomain>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<TableADTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<TableADTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Either<TableADTO, ErrorDomain>> UpdateAsync(TableADTO dto)
    {
        throw new NotImplementedException();
    }
}