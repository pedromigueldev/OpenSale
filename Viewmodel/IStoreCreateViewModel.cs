
using System.ComponentModel;
using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public interface IStoreCreateViewModel : INotifyPropertyChanged
{
    Task<Either<StoreDTO, Error>> CreateAsync(StoreDTO supplierDTO);
}