
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.ViewModel;

public class TableAViewModel(IService<TableADTO> service) : IViewModel<TableADTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new () {ItemsPerPage = 10};

    public Task<Either<TableADTO, ErrorDomain>> CreateAsync(TableADTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(TableADTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<TableADTO, ErrorDomain>> EditAsync(TableADTO dto)
    {
        throw new NotImplementedException();
    }

    public ValueTask<GridItemsProviderResult<TableADTO>> GetDataAsync(GridItemsProviderRequest<TableADTO> request)
    {
        throw new NotImplementedException();
    }

    public Task<Either<TableADTO, ErrorDomain>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<TableADTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
    {
        return await service.GetAllAsync(filter);
    }
}