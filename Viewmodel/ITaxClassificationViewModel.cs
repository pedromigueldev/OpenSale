using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public interface ITaxClassificationViewModel
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    Task<Either<TaxClassificationDTO, Error>> CreateAsync(TaxClassificationDTO dto);
    Task<Either<TaxClassificationDTO, Error>> EditAsync(TaxClassificationDTO dto);
    Task<Either<IEnumerable<TaxClassificationDTO>, Error>> SearchAsync(QueryFilter filter);
    Task<Either<bool, Error>> DeleteAsync(TaxClassificationDTO dto);
    Task<Either<TaxClassificationDTO, Error>> LoadAsync(int id);
    ValueTask<GridItemsProviderResult<TaxClassificationDTO>> GetDataAsync(GridItemsProviderRequest<TaxClassificationDTO> request);
}