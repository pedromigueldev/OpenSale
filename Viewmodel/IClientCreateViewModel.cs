
using System.ComponentModel;
using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;
public interface IClientCreateViewModel : INotifyPropertyChanged
{
    string? ErrorMessage { get; }
    ClientDTO NewClient { get; set; }
    Task<Either<ClientDTO, Error>> CreateClientsAsync();
}