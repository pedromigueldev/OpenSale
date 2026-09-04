using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class SectionViewModel(IService<SectionDTO> service) : IViewModel<SectionDTO>
{
    public string SearchString { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public PaginationState Pagination { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    public Task<Either<SectionDTO, ErrorDomain>> CreateAsync(SectionDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(SectionDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<SectionDTO, ErrorDomain>> EditAsync(SectionDTO dto)
    {
        throw new NotImplementedException();
    }

    public ValueTask<GridItemsProviderResult<SectionDTO>> GetDataAsync(GridItemsProviderRequest<SectionDTO> request)
    {
        throw new NotImplementedException();
    }

    public Task<Either<SectionDTO, ErrorDomain>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<SectionDTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
    {
        return await service.GetAllAsync(filter);
    }
}