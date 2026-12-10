using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public class CityService(IDbContextFactory<ApiContext> ContextFactory, ILogger<CityService> Logger) : IService<CityDTO>
{
    public Task<Either<CityDTO, ErrorDomain>> CreateAsync(CityDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(CityDTO dto)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<CityDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        try
        { 
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.City.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                entity = entity.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search)
                );
            }
            
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(City), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(City), property.Type);

                entity = (IQueryable<City>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Select(c => City.ModelToDTO(c))
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing City.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all City");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<CityDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<CityDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<CityDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Either<CityDTO, ErrorDomain>> UpdateAsync(CityDTO dto)
    {
        throw new NotImplementedException();
    }
}