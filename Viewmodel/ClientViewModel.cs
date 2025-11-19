using System.ComponentModel;
using Microsoft.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class ClientViewModel (IService<ClientDTO> clientService) : IClientViewModel
{
    private readonly IService<ClientDTO> _clientService = clientService;
    public IQueryable<ClientDTO>? Clients { get; set; }
    public ClientDTO NewClient { get; set; } = new ClientDTO();

    public async Task<bool> CreateClientsAsync(ClientDTO client)
    {
        return await _clientService.CreateAsync(client) is not null;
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