using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Extensions;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public class StockService(IDbContextFactory<ApiContext> ContextFactory, ILogger<StockService> Logger) : IService<StockDTO>
{
    public Task<Either<StockDTO, ErrorDomain>> CreateAsync(StockDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(StockDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<StockDTO, ErrorDomain>> UpdateAsync(StockDTO dto)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<StockDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.Stock
                .AsNoTracking();


            if (!filter.HasFKs.IsNullOrEmpty())
            {
                entity = entity.HasFks(filter.HasFKs, e => e switch
                    {
                        Filter<ProductDTO>(var Id) => ("ProductId", Id),
                        Filter<StockLocationDTO>(var Id) => ("StockLocationId", Id),
                        _ => throw new InvalidCastException()
                    });
            }
            
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                entity = entity.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search)
                );
            }

            if (!filter.HasFKs.IsNullOrEmpty())
            {
                entity = entity.HasFks(filter.HasFKs, e => e switch
                    {
                        Filter<ProductDTO>(var Id) => ("ProductId", Id),
                        Filter<StockLocationDTO>(var Id) => ("StockLocationId", Id),
                        _ => throw new InvalidCastException()
                    });
            }
            
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(Stock), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(Stock), property.Type);

                entity = (IQueryable<Stock>)method.Invoke(null, [entity, selector])!;
            }
            
            return await entity
                .Select(c => Stock.ModelToDTO(c))
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable sections.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all sections");
            return ErrorDomain.UnknownError;
        }
    }

    // Source - https://stackoverflow.com/a/49670307
// Posted by Marc Gravell, modified by community. See post 'Timeline' for change history
// Retrieved 2026-09-16, License - CC BY-SA 3.0

    static Expression<Func<T, bool>> Where<T, TRet, TList>(Expression<Func<T, TRet>> selector, IEnumerable<TList> values)
    {
        Expression? result = null;
        foreach (var val in values)
        {
            var match = Expression.Equal(
                selector.Body,
                Expression.Constant(val, typeof(TList)));

            result = result == null ? match : Expression.AndAlso(result, match);
        }
        if (result == null) return x => true; // always match if no inputs

        return Expression.Lambda<Func<T, bool>>(result, selector.Parameters);
    }


    Task<Either<StockDTO, ErrorDomain>> IService<StockDTO>.GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<StockDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Stock
                .Include(sr => sr.Product)
                .Include(sr => sr.StockLocation)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(sr =>
                    sr.ShortId.ToString().Contains(filter.Search)
                );
            }
            return Left(query.Select(sr => Stock.ModelToDTO(sr)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable Stock.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all Stock");
            return ErrorDomain.UnknownError;
        }
    }

    Task<Either<IQueryable<StockDTO>, ErrorDomain>> IService<StockDTO>.GetQueryableAsync()
    {
        throw new NotImplementedException();
    }
}