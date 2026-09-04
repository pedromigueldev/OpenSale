

using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public interface IMarketingViewModel
{
    Task<Either<IEnumerable<SectionDTO>, ErrorDomain>> GetDataAsync();
    Task<Either<IEnumerable<GroupDTO>, ErrorDomain>> GetGroupsAsync();
    Task<Either<IEnumerable<SubgroupDTO>, ErrorDomain>> GetSubgroupsAsync();
    Task<Either<MarketingDTO, ErrorDomain>> CreateAsync(MarketingDTO dto);
    Task<Either<MarketingDTO, ErrorDomain>> UpdateAsync(MarketingDTO dto);
    Task<Either<bool, ErrorDomain>> DeleteAsync(MarketingDTO dto);
}