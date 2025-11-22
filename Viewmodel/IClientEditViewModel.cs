using OpenSale.DTO;

namespace OpenSale.ViewModel;

public interface IClientEditViewModel
{
    ClientDTO NewClient { get; set; }
    Task EditClientAsync(int id);
}