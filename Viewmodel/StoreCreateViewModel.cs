

using System.ComponentModel;
using System.Runtime.CompilerServices;
using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class StoreCreateViewModel(IService<StoreDTO> service) : IStoreCreateViewModel

{
    public event PropertyChangedEventHandler? PropertyChanged;

    public async Task<Either<StoreDTO, Error>> CreateAsync(StoreDTO NewEntity) => await service.CreateAsync(NewEntity);

    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null!)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}