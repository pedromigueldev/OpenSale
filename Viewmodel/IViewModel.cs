
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public interface IViewModel<T> where T : class
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    Task<Either<T, Error>> CreateAsync(T dto);
    Task<Either<T, Error>> EditAsync(T dto);
    Task<Either<IEnumerable<T>, Error>> SearchAsync(QueryFilter filter);
    Task<Either<bool, Error>> DeleteAsync(T dto);
    Task<Either<T, Error>> LoadAsync(int id);
    ValueTask<GridItemsProviderResult<T>> GetDataAsync(GridItemsProviderRequest<T> request);
}