using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public interface IProductBatchAlteringViewModel
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    ValueTask<GridItemsProviderResult<ProductDTO>> GetFilteredDataAsync(GridItemsProviderRequest<Product> request, ProductBatchFilter filter);
    ValueTask<Either<List<ProductDTO>, Error>> ProductBatchEdit(IEnumerable<ProductDTO> selectedProducts, ProductBatchAlteringDTO productBatchAlteringDTO);
}