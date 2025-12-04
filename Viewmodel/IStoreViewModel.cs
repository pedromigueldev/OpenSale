
using System.ComponentModel;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public interface IStoreViewModel : INotifyPropertyChanged
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    IQueryable<StoreDTO>? Entities { get; set; }
    ValueTask<GridItemsProviderResult<StoreDTO>> GetDataAsync(GridItemsProviderRequest<StoreDTO> request);
    Task<Either<bool, Error>> DeleteAsync(StoreDTO dto);
}