using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class MarketingViewModel (IService<MarketingDTO> service,
                                 IService<SectionDTO> sectionService,
                                 IService<GroupDTO> groupService,
                                 IService<SubgroupDTO> subgroupService) : IMarketingViewModel
{
     public async Task<Either<MarketingDTO, Error>> CreateAsync(MarketingDTO dto)
    {
        return await service.CreateAsync(dto);
    }

    public async Task<Either<IEnumerable<SectionDTO>, Error>> GetDataAsync()
    {
        return await sectionService.GetAllAsync(new QueryFilter ());
    }
    public async Task<Either<IEnumerable<GroupDTO>, Error>> GetGroupsAsync() {
        return await groupService.GetAllAsync(new QueryFilter ());
    }
    public async Task<Either<IEnumerable<SubgroupDTO>, Error>> GetSubgroupsAsync() {
        return await subgroupService.GetAllAsync(new QueryFilter ());
    }
    public async Task<Either<bool, Error>> DeleteAsync(MarketingDTO dto)
    {
        return await service.DeleteAsync(dto);
    }

    public async Task<Either<MarketingDTO, Error>> UpdateAsync(MarketingDTO dto)
    {
        return await service.UpdateAsync(dto);
    }
}