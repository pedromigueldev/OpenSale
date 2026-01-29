using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public class CityService(IDbContextFactory<ApiContext> ContextFactory, ILogger<CityService> Logger) : IService<CityDTO>
{
    public Task<Either<CityDTO, Error>> CreateAsync(CityDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, Error>> DeleteAsync(CityDTO dto)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<CityDTO>, Error>> GetAllAsync(QueryFilter filter)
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
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all City");
            return Error.UnknownError;
        }
    }

    public Task<Either<CityDTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<CityDTO>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<CityDTO>, Error>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Either<CityDTO, Error>> UpdateAsync(CityDTO dto)
    {
        throw new NotImplementedException();
    }
}