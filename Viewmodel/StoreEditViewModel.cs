
using System.ComponentModel;
using System.Runtime.CompilerServices;
using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class StoreEditViewModel(IService<StoreDTO> service) : IStoreEditViewModel
{   
    public event PropertyChangedEventHandler ? PropertyChanged;

    public virtual void OnPropertyChanged([CallerMemberName] string propertyName = null!)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public async Task<Either<bool, Error>> EditAsync(StoreDTO NewEntity, int id) => 
        NewEntity.ShortId != id 
        ? StoreError.NotFound 
        : (await service.UpdateAsync(NewEntity.Id, NewEntity)).BiMap(cli => true, error => error);
        
    public async Task<Either<StoreDTO, Error>> LoadAsync(int id) => await service.GetByIdAsync(id);
}