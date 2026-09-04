using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class GroupViewModel(IService<GroupDTO> service) : IViewModel<GroupDTO>
{
    public string SearchString { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public PaginationState Pagination { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    public Task<Either<GroupDTO, ErrorDomain>> CreateAsync(GroupDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(GroupDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<GroupDTO, ErrorDomain>> EditAsync(GroupDTO dto)
    {
        throw new NotImplementedException();
    }

    public ValueTask<GridItemsProviderResult<GroupDTO>> GetDataAsync(GridItemsProviderRequest<GroupDTO> request)
    {
        throw new NotImplementedException();
    }

    public Task<Either<GroupDTO, ErrorDomain>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<GroupDTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
    {
        return await service.GetAllAsync(filter);
    }
}