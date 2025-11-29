using System.ComponentModel;
using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public interface IClientEditViewModel : INotifyPropertyChanged
{
    ClientDTO NewClient { get; set; }
    Task<Either<ClientDTO, Error>> LoadClientAsync(int id);
    Task<Either<bool, Error>> EditClientAsync(int id);
}