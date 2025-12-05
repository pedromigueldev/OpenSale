using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.Viewmodel;

public class MarketingViewModel (IService<SectionDTO> section) : IIMarketingViewModel
{
    public async Task<Either<IEnumerable<SectionDTO>, Error>> GetDataAsync()
    {
        return await section.GetAllAsync(new QueryFilter { Page = 1, PageSize = 20 });
    }
}