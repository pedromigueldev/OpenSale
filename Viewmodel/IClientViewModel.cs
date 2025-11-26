
using System.ComponentModel;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.ViewModel;
public interface IClientViewModel : INotifyPropertyChanged
{
    PersonType? DocumentFilter {get;set;}
    FluentDataGrid<ClientDTO> DataGrid {get;set;}
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    ClientDTO NewClient { get; set; }
    IQueryable<ClientDTO>? Clients { get; set; }
    // Task LoadClients ();
    ValueTask<GridItemsProviderResult<ClientDTO>> GetDataAsync(GridItemsProviderRequest<ClientDTO> request);
    Task<bool> CreateClientsAsync ();
    Task<bool> DeleteClientAsync(ClientDTO dto);
}