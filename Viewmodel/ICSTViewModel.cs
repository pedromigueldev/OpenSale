using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public interface ICSTViewModel
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    Task<Either<CSTDTO, ErrorDomain>> CreateAsync(CSTDTO dto);
    Task<Either<CSTDTO, ErrorDomain>> EditAsync(CSTDTO dto);
    Task<Either<bool, ErrorDomain>> DeleteAsync(CSTDTO dto);
    Task<Either<IEnumerable<CSTDTO>, ErrorDomain>> SearchAsync(QueryFilter filter);
    ValueTask<GridItemsProviderResult<CSTDTO>> GetDataAsync(GridItemsProviderRequest<CSTDTO> request);
}