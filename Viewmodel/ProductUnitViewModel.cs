using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class ProductUnitViewModel(IService<ProductUnitDTO> service) : IProductUnitViewModel
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new PaginationState() { ItemsPerPage = 10 };
    public Task<Either<ProductUnitDTO, Error>> CreateAsync(ProductUnitDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, Error>> DeleteAsync(ProductUnitDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<ProductUnitDTO, Error>> EditAsync(ProductUnitDTO dto)
    {
        throw new NotImplementedException();
    }

    public ValueTask<GridItemsProviderResult<ProductUnitDTO>> GetDataAsync(GridItemsProviderRequest<ProductUnitDTO> request)
    {
        throw new NotImplementedException();
    }

    public Task<Either<ProductUnitDTO, Error>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<ProductUnitDTO>, Error>> SearchAsync(QueryFilter filter)
    {
        return await service.GetAllAsync(filter);
    }
}