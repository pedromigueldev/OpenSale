using System.ComponentModel;
using OpenSale.DTO;

namespace OpenSale.ViewModel;

public interface IClientEditViewModel : INotifyPropertyChanged
{
    ClientDTO NewClient { get; set; }
    Task LoadClientAsync(int id);
    Task<bool> EditClientAsync(int id);
}