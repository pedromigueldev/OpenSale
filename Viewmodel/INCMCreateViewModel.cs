using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public interface INCMCreateViewModel
{
    Task<Either<NcmDTO, Error>> CreateAsync(NcmDTO dto);
};