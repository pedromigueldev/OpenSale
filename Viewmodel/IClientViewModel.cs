
using System.ComponentModel;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;
public interface IClientViewModel : INotifyPropertyChanged
{
    PersonType? DocumentFilter {get;set;}
    FluentDataGrid<ClientDTO> DataGrid {get;set;}
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    IQueryable<ClientDTO>? Clients { get; set; }
    ValueTask<GridItemsProviderResult<ClientDTO>> GetDataAsync(GridItemsProviderRequest<ClientDTO> request);
    Task<Either<bool, Error>> DeleteClientAsync(ClientDTO dto);
}