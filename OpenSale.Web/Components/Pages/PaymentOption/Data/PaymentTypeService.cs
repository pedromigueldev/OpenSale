
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public class PaymentTypeService (IDbContextFactory<ApiContext> ContextFactory, ILogger<PaymentTypeService> Logger) : IService<PaymentTypeDTO>
{
    public Task<Either<PaymentTypeDTO, ErrorDomain>> CreateAsync(PaymentTypeDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(PaymentTypeDTO dto)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<PaymentTypeDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        try
        { 
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.PaymentType.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                entity = entity.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    c.Code.ToString().Contains(filter.Search) ||
                    (c.Description != null && c.Description.Contains(filter.Search))
                );
            }
            
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(PaymentType), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(PaymentType), property.Type);

                entity = (IQueryable<PaymentType>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Select(c => c.ModelToDTO())
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing payment types.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all payment types");
            return ErrorDomain.UnknownError;
        }
        
    }

    public Task<Either<PaymentTypeDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<PaymentTypeDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<PaymentTypeDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Either<PaymentTypeDTO, ErrorDomain>> UpdateAsync(PaymentTypeDTO dto)
    {
        throw new NotImplementedException();
    }
}