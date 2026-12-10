
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.ViewModel;

public interface IViewModel<T> where T : class
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    Task<Either<T, ErrorDomain>> CreateAsync(T dto);
    Task<Either<T, ErrorDomain>> EditAsync(T dto);
    Task<Either<IEnumerable<T>, ErrorDomain>> SearchAsync(QueryFilter filter);
    Task<Either<bool, ErrorDomain>> DeleteAsync(T dto);
    Task<Either<T, ErrorDomain>> LoadAsync(int id);
    ValueTask<GridItemsProviderResult<T>> GetDataAsync(GridItemsProviderRequest<T> request);
}