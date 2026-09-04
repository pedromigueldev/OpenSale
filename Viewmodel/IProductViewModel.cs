using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;
public interface IProductViewModel
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    Task<Either<ProductDTO, ErrorDomain>> CreateAsync(ProductDTO dto);
    Task<Either<ProductDTO, ErrorDomain>> EditAsync(ProductDTO dto);
    Task<Either<IEnumerable<ProductDTO>, ErrorDomain>> SearchAsync(QueryFilter filter);
    Task<Either<bool, ErrorDomain>> DeleteAsync(ProductDTO dto);
    Task<Either<ProductDTO, ErrorDomain>> LoadAsync(int id);
    ValueTask<GridItemsProviderResult<ProductDTO>> GetDataAsync(GridItemsProviderRequest<ProductDTO> request);
    Task<Either<SimilarProductsResult, ErrorDomain>> ShowSimilarProductsDialogAsync(ProductDTO product, List<Guid> storeIds);
}