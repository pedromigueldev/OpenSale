
using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class SupplierEditViewModel(IService<SupplierDTO> supplierService) : ISupplierEditViewModel
{   
    public async Task<Either<bool, Error>> EditAsync(SupplierDTO NewClient, int id) => 
        NewClient.ShortId != id 
        ? ClientError.NotFound 
        : (await supplierService.UpdateAsync(NewClient.Id, NewClient)).BiMap(cli => true, error => error);
        
    public async Task<Either<SupplierDTO, Error>> LoadAsync(int id) => await supplierService.GetByIdAsync(id);
}