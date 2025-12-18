using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public interface ICESTViewModel
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    Task<Either<CESTDTO, Error>> CreateAsync(CESTDTO dto);
    Task<Either<CESTDTO, Error>> EditAsync(CESTDTO dto);
    Task<Either<bool, Error>> DeleteAsync(CESTDTO dto);
    Task<Either<IEnumerable<CESTDTO>, Error>> SearchAsync(QueryFilter filter);
    ValueTask<GridItemsProviderResult<CESTDTO>> GetDataAsync(GridItemsProviderRequest<CESTDTO> request);
}