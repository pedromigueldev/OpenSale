

using System.ComponentModel;
using System.Runtime.CompilerServices;
using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class SupplierCreateViewModel(IService<SupplierDTO> supplierService) : ISupplierCreateViewModel
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public async Task<Either<SupplierDTO, Error>> CreateClientsAsync(SupplierDTO NewClient) => await supplierService.CreateAsync(NewClient);

    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null!)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}