
using Microsoft.FluentUI.AspNetCore.Components;

namespace OpenSale.Web.ViewModel;

public interface IBatchAlter<A, B, C>
{
    ValueTask<GridItemsProviderResult<A>> GetFilteredDataAsync(GridItemsProviderRequest<B> request, C filter);
}