

using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.Viewmodel;

public interface IMarketingViewModel
{
    Task<Either<IEnumerable<SectionDTO>, Error>> GetDataAsync();
    Task<Either<IEnumerable<GroupDTO>, Error>> GetGroupsAsync();
    Task<Either<IEnumerable<SubgroupDTO>, Error>> GetSubgroupsAsync();
    Task<Either<MarketingDTO, Error>> CreateAsync(MarketingDTO dto);
    Task<Either<MarketingDTO, Error>> UpdateAsync(MarketingDTO dto);
    Task<Either<bool, Error>> DeleteAsync(MarketingDTO dto);
}