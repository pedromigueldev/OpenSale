
using OpenSale.DTO;

namespace OpenSale.ViewModel;
public interface IClientViewModel
{
    IQueryable<ClientDTO>? Clients { get; set; }
    Task LoadClients ();
}