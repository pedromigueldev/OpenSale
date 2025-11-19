using System.ComponentModel;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class ClientViewModel (IService<ClientDTO> clientService, IToastService toastService, NavigationManager Navigation ) : IClientViewModel
{
    private readonly IService<ClientDTO> _clientService = clientService;
    public ClientDTO NewClient { get; set; } = new ClientDTO();
    public IQueryable<ClientDTO>? Clients { get; set; }
    private readonly IToastService ToastService = toastService;
    public async Task<bool> CreateClientsAsync()
    {
        var res = await _clientService.CreateAsync(NewClient);

        if (res is not null) 
        {
            ToastService.ShowToast(
                ToastIntent.Success,
                "Cliente criado.",
                5000
            );
            Navigation.NavigateTo("/client");
        }
        else
        {
            ToastService.ShowToast(ToastIntent.Error, "Erro ao criar cliente.");
        }

        return res is not null;
    }

    public async Task LoadClients()
    {
        var c = await _clientService.GetAllAsync();
        Clients = c.AsQueryable();
    }

    public void HandlePersonTypeChange(ChangeEventArgs changeEventArgs)
    {
        var stringValue = changeEventArgs.Value?.ToString();

        if (string.IsNullOrWhiteSpace(stringValue) || stringValue == "-1")
        {
            NewClient.PersonType = PersonType.LegalPerson;
        }
        else
        {
            NewClient.PersonType = Enum.Parse<PersonType>(stringValue);
        }
    }
}