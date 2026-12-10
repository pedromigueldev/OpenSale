
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.ViewModel;

public class PaymentTypeViewModel (IDbContextFactory<ApiContext> ContextFactory,  ILogger<PaymentTypeViewModel> Logger) : IViewModel<PaymentTypeDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new ();

    public Task<Either<PaymentTypeDTO, ErrorDomain>> CreateAsync(PaymentTypeDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(PaymentTypeDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<PaymentTypeDTO, ErrorDomain>> EditAsync(PaymentTypeDTO dto)
    {
        throw new NotImplementedException();
    }

    public ValueTask<GridItemsProviderResult<PaymentTypeDTO>> GetDataAsync(GridItemsProviderRequest<PaymentTypeDTO> request)
    {
        throw new NotImplementedException();
    }

    public Task<Either<PaymentTypeDTO, ErrorDomain>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<PaymentTypeDTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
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
}