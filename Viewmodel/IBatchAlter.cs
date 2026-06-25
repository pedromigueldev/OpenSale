
using Microsoft.FluentUI.AspNetCore.Components;

namespace OpenSale.ViewModel;

public interface IBatchAlter<A, B, C>
{
    ValueTask<GridItemsProviderResult<A>> GetFilteredDataAsync(GridItemsProviderRequest<B> request, C filter);
}