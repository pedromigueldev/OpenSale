using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public interface ICSTViewModel
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    Task<Either<CSTDTO, Error>> CreateAsync(CSTDTO dto);
    Task<Either<CSTDTO, Error>> EditAsync(CSTDTO dto);
    Task<Either<bool, Error>> DeleteAsync(CSTDTO dto);
    Task<Either<IEnumerable<CSTDTO>, Error>> SearchAsync(QueryFilter filter);
    ValueTask<GridItemsProviderResult<CSTDTO>> GetDataAsync(GridItemsProviderRequest<CSTDTO> request);
}