
using System.ComponentModel;
using LanguageExt;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.ViewModel;
public interface IClientCreateViewModel : INotifyPropertyChanged
{
    string? ErrorMessage { get; }
    ClientDTO NewClient { get; set; }
    Task<Either<ClientDTO, string>> CreateClientsAsync();
}