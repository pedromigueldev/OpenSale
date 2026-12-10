using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.ViewModel;

public class CityViewModel(IService<CityDTO> service) : IViewModel<CityDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new () { ItemsPerPage = 10 };

    public Task<Either<CityDTO, ErrorDomain>> CreateAsync(CityDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(CityDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<CityDTO, ErrorDomain>> EditAsync(CityDTO dto)
    {
        throw new NotImplementedException();
    }

    public ValueTask<GridItemsProviderResult<CityDTO>> GetDataAsync(GridItemsProviderRequest<CityDTO> request)
    {
        throw new NotImplementedException();
    }

    public Task<Either<CityDTO, ErrorDomain>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<CityDTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
    {
        return await service.GetAllAsync(filter);
    }
}