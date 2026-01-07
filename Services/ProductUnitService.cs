using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public class ProductUnitService(IDbContextFactory<ApiContext> ContextFactory, ILogger<ProductUnitService> Logger) : IService<ProductUnitDTO>
{
    public Task<Either<ProductUnitDTO, Error>> CreateAsync(ProductUnitDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, Error>> DeleteAsync(ProductUnitDTO dto)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<ProductUnitDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        try
        { 
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.ProductUnit.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                entity = entity.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    (c.Description != null && c.Description.Contains(filter.Search))
                );
            }
            
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(ProductUnit), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(ProductUnit), property.Type);

                entity = (IQueryable<ProductUnit>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Select(c => ProductUnit.ModelToDTO(c))
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing ProductUnit.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all ProductUnit");
            return Error.UnknownError;
        }
    }

    public Task<Either<ProductUnitDTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<ProductUnitDTO>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<ProductUnitDTO>, Error>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Either<ProductUnitDTO, Error>> UpdateAsync(ProductUnitDTO dto)
    {
        throw new NotImplementedException();
    }
}