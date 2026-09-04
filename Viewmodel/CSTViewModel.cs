
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class CSTViewModel (IService<CSTDTO> service) : ICSTViewModel
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new () { ItemsPerPage = 10 };

    public Task<Either<CSTDTO, ErrorDomain>> CreateAsync(CSTDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(CSTDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<CSTDTO, ErrorDomain>> EditAsync(CSTDTO dto)
    {
        throw new NotImplementedException();
    }

    public ValueTask<GridItemsProviderResult<CSTDTO>> GetDataAsync(GridItemsProviderRequest<CSTDTO> request)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<CSTDTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
    {
        return await service.GetAllAsync(filter);
    }
}