

using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.Viewmodel;

public interface IIMarketingViewModel
{
    Task<Either<IEnumerable<SectionDTO>, Error>> GetDataAsync();
}