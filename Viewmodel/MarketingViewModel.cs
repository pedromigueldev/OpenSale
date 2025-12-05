using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.Viewmodel;

public class MarketingViewModel (IService<MarketingDTO> service, IService<SectionDTO> sectionService) : IMarketingViewModel
{
    public async Task<Either<MarketingDTO, Error>> CreateAsync(MarketingDTO dto)
    {
        return await service.CreateAsync(dto);
    }

    public async Task<Either<IEnumerable<SectionDTO>, Error>> GetDataAsync()
    {
        return await sectionService.GetAllAsync(new QueryFilter ());
    }
}