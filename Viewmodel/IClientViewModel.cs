
using Microsoft.AspNetCore.Components;
using OpenSale.DTO;

namespace OpenSale.ViewModel;
public interface IClientViewModel
{
    ClientDTO NewClient { get; set; }
    IQueryable<ClientDTO>? Clients { get; set; }
    Task LoadClients ();
    Task<bool> CreateClientsAsync (ClientDTO client);
    void HandlePersonTypeChange(ChangeEventArgs changeEventArgs);
}