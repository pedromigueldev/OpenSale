
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public class TableAService(IDbContextFactory<ApiContext> ContextFactory, ILogger<TableAService> Logger) : IService<TableADTO>
{
    public Task<Either<TableADTO, Error>> CreateAsync(TableADTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, Error>> DeleteAsync(TableADTO dto)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<TableADTO>, Error>> GetAllAsync(QueryFilter filter)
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
                    EF.Functions.ILike(c.Code.ToString(),  $"{search}%")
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
            Logger.LogError(ex, "Database error listing suppliers.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all suppliers");
            return Error.UnknownError;
        }
    }

    public Task<Either<TableADTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<TableADTO>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<TableADTO>, Error>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Either<TableADTO, Error>> UpdateAsync(TableADTO dto)
    {
        throw new NotImplementedException();
    }
}