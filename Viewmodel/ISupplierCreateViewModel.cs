
using System.ComponentModel;
using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;
public interface ISupplierCreateViewModel : INotifyPropertyChanged
{
    Task<Either<SupplierDTO, Error>> CreateClientsAsync(SupplierDTO supplierDTO);
}