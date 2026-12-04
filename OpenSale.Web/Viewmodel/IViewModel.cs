
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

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