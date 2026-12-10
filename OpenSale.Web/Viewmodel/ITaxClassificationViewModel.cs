using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.ViewModel;

public interface ITaxClassificationViewModel
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    Task<Either<TaxClassificationDTO, ErrorDomain>> CreateAsync(TaxClassificationDTO dto);
    Task<Either<TaxClassificationDTO, ErrorDomain>> EditAsync(TaxClassificationDTO dto);
    Task<Either<IEnumerable<TaxClassificationDTO>, ErrorDomain>> SearchAsync(QueryFilter filter);
    Task<Either<bool, ErrorDomain>> DeleteAsync(TaxClassificationDTO dto);
    Task<Either<TaxClassificationDTO, ErrorDomain>> LoadAsync(int id);
    ValueTask<GridItemsProviderResult<TaxClassificationDTO>> GetDataAsync(GridItemsProviderRequest<TaxClassificationDTO> request);
}