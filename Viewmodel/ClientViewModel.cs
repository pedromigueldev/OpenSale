using System.ComponentModel;
using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class ClientViewModel (IService<ClientDTO> clientService) : IClientViewModel
{
    public event PropertyChangedEventHandler? PropertyChanged;
    private readonly IService<ClientDTO> _clientService = clientService;
    public IQueryable<ClientDTO>? Clients { get; set; }

    public async Task LoadClients()
    {
        var c = await _clientService.GetAllAsync();
        Clients = c.AsQueryable();
    }
}