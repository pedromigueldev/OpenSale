
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;
public interface IProductUnitViewModel
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    Task<Either<ProductUnitDTO, Error>> CreateAsync(ProductUnitDTO dto);
    Task<Either<ProductUnitDTO, Error>> EditAsync(ProductUnitDTO dto);
    Task<Either<IEnumerable<ProductUnitDTO>, Error>> SearchAsync(QueryFilter filter);
    Task<Either<bool, Error>> DeleteAsync(ProductUnitDTO dto);
    Task<Either<ProductUnitDTO, Error>> LoadAsync(int id);
    ValueTask<GridItemsProviderResult<ProductUnitDTO>> GetDataAsync(GridItemsProviderRequest<ProductUnitDTO> request);
}