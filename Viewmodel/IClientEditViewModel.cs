using System.ComponentModel;
using OpenSale.DTO;

namespace OpenSale.ViewModel;

public interface IClientEditViewModel : INotifyPropertyChanged
{
    ClientDTO NewClient { get; set; }
    Task EditClientAsync(int id);
    Task LoadClientAsync(int id);
}