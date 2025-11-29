using System.ComponentModel;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class ClientEditViewModel(IService<ClientDTO> clientService) : IClientEditViewModel
{
    private readonly IService<ClientDTO> _clientService = clientService;
    public event PropertyChangedEventHandler? PropertyChanged;

    private ClientDTO _newClient = new();
    public ClientDTO NewClient
    {
        get => _newClient;
        set
        {
            _newClient = value;
            OnPropertyChanged(nameof(NewClient));
        }
    }

    public async Task<bool> EditClientAsync(int id)
    {
        if (NewClient.ShortId != id)
            return false;

        var result = await _clientService.UpdateAsync(NewClient.Id, NewClient);

        return result.Match(cli => true, error => false); // TODO: HANDLE THE ERROR PROPERLY!!
    }

    public async Task LoadClientAsync(int id)
    {
        var client = await _clientService.GetByIdAsync(id);

        client.IfLeft(
            cli => NewClient = cli
        ); // TODO: HANDLE THE ERROR!
    }

    protected virtual void OnPropertyChanged(string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
