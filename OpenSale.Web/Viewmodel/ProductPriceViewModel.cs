using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.ViewModel;

public class ProductPriceViewModel (IService<ProductPriceDTO> service) : IViewModel<ProductPriceDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new () { ItemsPerPage = 10 };

    public async Task<Either<ProductPriceDTO, ErrorDomain>> CreateAsync(ProductPriceDTO dto)
    {
        return await service.CreateAsync(dto);
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(ProductPriceDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<ProductPriceDTO, ErrorDomain>> EditAsync(ProductPriceDTO dto)
    {
        throw new NotImplementedException();
    }

    public ValueTask<GridItemsProviderResult<ProductPriceDTO>> GetDataAsync(GridItemsProviderRequest<ProductPriceDTO> request)
    {
        throw new NotImplementedException();
    }

    public Task<Either<ProductPriceDTO, ErrorDomain>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<ProductPriceDTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
    {
        return await service.GetAllAsync(filter);
    }
}