
using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class NCMCreateViewModel (IService<NcmDTO> service) : INCMCreateViewModel
{
    public async Task<Either<NcmDTO, Error>> CreateAsync(NcmDTO dto)
    {
        return await service.CreateAsync(dto);
    }
}