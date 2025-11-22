using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class ClientEditViewModel(IService<ClientDTO> ClientService) : IClientEditViewModel
{
    public ClientDTO NewClient { get; set; } = new ClientDTO();

    public async Task EditClientAsync(int id)
    {
        await ClientService.UpdateAsync(id, NewClient);
    }
}