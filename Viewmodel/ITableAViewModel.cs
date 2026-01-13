using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public interface ITableAViewModel
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    Task<Either<TableADTO, Error>> CreateAsync(TableADTO dto);
    Task<Either<TableADTO, Error>> EditAsync(TableADTO dto);
    Task<Either<IEnumerable<TableADTO>, Error>> SearchAsync(QueryFilter filter);
    Task<Either<bool, Error>> DeleteAsync(TableADTO dto);
    Task<Either<TableADTO, Error>> LoadAsync(int id);
    ValueTask<GridItemsProviderResult<TableADTO>> GetDataAsync(GridItemsProviderRequest<TableADTO> request);
}