using System.ComponentModel;
using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public interface ISupplierEditViewModel // : INotifyPropertyChanged
{
    Task<Either<SupplierDTO, Error>> LoadAsync(int id);
    Task<Either<bool, Error>> EditAsync(SupplierDTO NewEntity, int id);
}