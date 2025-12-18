
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;
public interface INCMViewModel
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    Task<Either<NcmDTO, Error>> CreateAsync(NcmDTO dto);
    Task<Either<NcmDTO, Error>> EditAsync(NcmDTO dto);
    Task<Either<IEnumerable<NcmDTO>, Error>> SearchAsync(QueryFilter filter);
    Task<Either<bool, Error>> DeleteAsync(NcmDTO dto);
    Task<Either<NcmDTO, Error>> LoadAsync(int id);
    ValueTask<GridItemsProviderResult<NcmDTO>> GetDataAsync(GridItemsProviderRequest<NcmDTO> request);
   
}