using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using LanguageExt;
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
    
    public async Task<Either<ClientDTO, string>> CreateClientsAsync()
    {
        return await _clientService.CreateAsync(NewClient);
    }
    
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null!)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}