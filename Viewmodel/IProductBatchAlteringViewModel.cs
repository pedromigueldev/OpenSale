using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public interface IProductBatchAlteringViewModel
{
    public bool SelectAll { get; set; }
    public List<SimilarDTO> Similars { get; set; }
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    ValueTask<GridItemsProviderResult<ProductDTO>> GetFilteredDataAsync(GridItemsProviderRequest<Product> request, ProductBatchFilter filter);
    ValueTask<Either<List<ProductDTO>, ErrorDomain>> ProductBatchEdit(IEnumerable<ProductDTO> selectedProducts, ProductBatchAlteringDTO productBatchAlteringDTO);
    ValueTask<Either<List<ProductDTO>, ErrorDomain>> ProductBatchEditAllAsync( ProductBatchFilter filter, ProductBatchAlteringDTO productBatchAlteringDTO);

}