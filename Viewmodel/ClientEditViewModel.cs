using System.ComponentModel;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class ClientEditViewModel(IService<ClientDTO> clientService, IToastService toastService) : IClientEditViewModel
{
    private readonly IService<ClientDTO> _clientService = clientService;
    private readonly IToastService _toastService = toastService;
    public event PropertyChangedEventHandler? PropertyChanged;
    private ClientDTO _newClient = new ClientDTO();
    public ClientDTO NewClient
    {
        get => _newClient;
        set
        {
            _newClient = value;
            OnPropertyChanged(nameof(NewClient));
        }
    }
    public async Task EditClientAsync(int id)
    {
        if (NewClient.ShortId == id)
        {
            _toastService.ShowToast(ToastIntent.Error, "Erro ao editar cliente.");
            return;
        }

        var res = await _clientService.UpdateAsync(NewClient.Id, NewClient);
        if (res is not null)
        {
            _toastService.ShowToast(
                ToastIntent.Success,
                "Cliente atualizado.",
                5000
            );
        }
        else
        {
            _toastService.ShowToast(ToastIntent.Error, "Erro ao editar cliente.");
        }
    }

    public async Task LoadClientAsync(int id)
    {
        var client = await _clientService.GetByIdAsync(id);
        if (client != null)
        {
            NewClient = client;
        }
    }
    
    protected virtual void OnPropertyChanged(string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}