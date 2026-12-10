using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public class TableBService(IDbContextFactory<ApiContext> ContextFactory, ILogger<TableBService> Logger) : IService<TableBDTO>
{
    public Task<Either<TableBDTO, ErrorDomain>> CreateAsync(TableBDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(TableBDTO dto)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<TableBDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        try
        { 
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.TableB.AsNoTracking().AsQueryable();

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
                var param = Expression.Parameter(typeof(TableB), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(TableB), property.Type);

                entity = (IQueryable<TableB>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Select(c => TableB.ModelToDTO(c))
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing tableB.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all tableB");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<TableBDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<TableBDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<TableBDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Either<TableBDTO, ErrorDomain>> UpdateAsync(TableBDTO dto)
    {
        throw new NotImplementedException();
    }
}