using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class ClientEditViewModel(IService<ClientDTO> ClientService, IToastService ToastService, NavigationManager Navigation) : IClientEditViewModel
{
    public ClientDTO NewClient { get; set; } = new ClientDTO();
    public async Task EditClientAsync(int id)
    {
        if (NewClient.ShortId != id)
        {
            ToastService.ShowToast(ToastIntent.Error, "Erro ao editar cliente.");
            return;
        }

        var res = await ClientService.UpdateAsync(NewClient.Id, NewClient);;
        if (res is not null)
        {
            ToastService.ShowToast(
                ToastIntent.Success,
                "Cliente atualizado.",
                5000
            );
        } else
            ToastService.ShowToast(ToastIntent.Error, "Erro ao editar cliente.");
    }
}