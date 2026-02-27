using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.ViewModel;

public interface IProductBatchAlteringViewModel
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    ValueTask<GridItemsProviderResult<ProductDTO>> GetFilteredDataAsync(GridItemsProviderRequest<Product> request, ProductBatchFilter filter);
}