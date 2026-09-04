
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;
public interface IProductUnitViewModel
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    Task<Either<ProductUnitDTO, ErrorDomain>> CreateAsync(ProductUnitDTO dto);
    Task<Either<ProductUnitDTO, ErrorDomain>> EditAsync(ProductUnitDTO dto);
    Task<Either<IEnumerable<ProductUnitDTO>, ErrorDomain>> SearchAsync(QueryFilter filter);
    Task<Either<bool, ErrorDomain>> DeleteAsync(ProductUnitDTO dto);
    Task<Either<ProductUnitDTO, ErrorDomain>> LoadAsync(int id);
    ValueTask<GridItemsProviderResult<ProductUnitDTO>> GetDataAsync(GridItemsProviderRequest<ProductUnitDTO> request);
}