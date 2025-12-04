
using System.ComponentModel;
using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public interface IStoreEditViewModel : INotifyPropertyChanged
{
    Task<Either<StoreDTO, Error>> LoadAsync(int id);
    Task<Either<bool, Error>> EditAsync(StoreDTO NewEntity, int id);
}