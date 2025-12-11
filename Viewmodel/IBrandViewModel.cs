
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public interface IBrandViewModel
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }

    Task<Either<BrandDTO, Error>> CreateAsync(BrandDTO dto);
    Task<Either<BrandDTO, Error>> EditAsync(BrandDTO dto);
    Task<Either<bool, Error>> DeleteAsync(BrandDTO dto);
    ValueTask<GridItemsProviderResult<BrandDTO>> GetDataAsync(GridItemsProviderRequest<BrandDTO> request);
}