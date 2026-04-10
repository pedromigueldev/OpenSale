using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;
public interface IProductViewModel
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    Task<Either<ProductDTO, Error>> CreateAsync(ProductDTO dto);
    Task<Either<ProductDTO, Error>> EditAsync(ProductDTO dto);
    Task<Either<IEnumerable<ProductDTO>, Error>> SearchAsync(QueryFilter filter);
    Task<Either<bool, Error>> DeleteAsync(ProductDTO dto);
    Task<Either<ProductDTO, Error>> LoadAsync(int id);
    ValueTask<GridItemsProviderResult<ProductDTO>> GetDataAsync(GridItemsProviderRequest<ProductDTO> request);
    Task<Either<SimilarProductsResult, Error>> ShowSimilarProductsDialogAsync(ProductDTO product, List<Guid> storeIds);
}