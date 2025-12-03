
using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class SupplierEditViewModel(IService<SupplierDTO> supplierService) : ISupplierEditViewModel
{   
    public async Task<Either<bool, Error>> EditAsync(SupplierDTO NewEntity, int id) => 
        NewEntity.ShortId != id 
        ? SupplierError.NotFound 
        : (await supplierService.UpdateAsync(NewEntity.Id, NewEntity)).BiMap(cli => true, error => error);
        
    public async Task<Either<SupplierDTO, Error>> LoadAsync(int id) => await supplierService.GetByIdAsync(id);
}