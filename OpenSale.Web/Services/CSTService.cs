using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public class CSTService (IDbContextFactory<ApiContext> ContextFactory, ILogger<CSTService> Logger) : IService<CSTDTO>
{
    public Task<Either<CSTDTO, ErrorDomain>> CreateAsync(CSTDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(CSTDTO dto)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<CSTDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        try
        { 
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.CST.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                entity = entity.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    (c.Description != null && c.Description.Contains(filter.Search)) ||
                    (c.CSTCode != null && EF.Functions.ILike(c.CSTCode,  $"{filter.Search}%"))
                );
            }
            
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(CST), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(CST), property.Type);

                entity = (IQueryable<CST>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Select(c => CST.ModelToDTO(c))
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing CST.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all CST");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<CSTDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<CSTDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<CSTDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Either<CSTDTO, ErrorDomain>> UpdateAsync(CSTDTO dto)
    {
        throw new NotImplementedException();
    }
}