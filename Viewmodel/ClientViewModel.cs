using System.ComponentModel;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class ClientViewModel (IService<ClientDTO> clientService) : IClientViewModel
{
    private readonly IService<ClientDTO> _clientService = clientService;
    public ClientDTO NewClient { get; set; } = new ClientDTO();
    public IQueryable<ClientDTO>? Clients { get; set; }
    public async Task<bool> CreateClientsAsync()
    {
        var res = await _clientService.CreateAsync(NewClient);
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