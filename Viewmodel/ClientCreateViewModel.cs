using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Components.Pages.Client.Create;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class ClientCreateViewModel(IService<ClientDTO> clientService) : IClientCreateViewModel
{
    public event PropertyChangedEventHandler? PropertyChanged;
    private readonly IService<ClientDTO> _clientService = clientService;
    public string? ErrorMessage { get; private set; }
    public ClientDTO NewClient { get; set; } = new ClientDTO
    {
        PersonType = PersonType.NaturalPerson,
        CreditLimit = 0,
        Country = "Brasil"
    };
    
    public async Task<bool> CreateClientsAsync()
    {
        try
        {
            var res = await _clientService.CreateAsync(NewClient);
            if (res is null)
                return false;
            return true;
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            return false;
        }
    }
    
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null!)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}