using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class SubgroupViewModel(IService<SubgroupDTO> service) : IViewModel<SubgroupDTO>
{
    public string SearchString { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public PaginationState Pagination { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    public Task<Either<SubgroupDTO, Error>> CreateAsync(SubgroupDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, Error>> DeleteAsync(SubgroupDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<SubgroupDTO, Error>> EditAsync(SubgroupDTO dto)
    {
        throw new NotImplementedException();
    }

    public ValueTask<GridItemsProviderResult<SubgroupDTO>> GetDataAsync(GridItemsProviderRequest<SubgroupDTO> request)
    {
        throw new NotImplementedException();
    }

    public Task<Either<SubgroupDTO, Error>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<SubgroupDTO>, Error>> SearchAsync(QueryFilter filter)
    {
        return await service.GetAllAsync(filter);
    }
}