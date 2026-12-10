using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.ViewModel;

public class TableBViewModel (IService<TableBDTO> service) : IViewModel<TableBDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new () { ItemsPerPage = 10 };

    public Task<Either<TableBDTO, ErrorDomain>> CreateAsync(TableBDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(TableBDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<TableBDTO, ErrorDomain>> EditAsync(TableBDTO dto)
    {
        throw new NotImplementedException();
    }

    public ValueTask<GridItemsProviderResult<TableBDTO>> GetDataAsync(GridItemsProviderRequest<TableBDTO> request)
    {
        throw new NotImplementedException();
    }

    public Task<Either<TableBDTO, ErrorDomain>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<TableBDTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
    {
        return await service.GetAllAsync(filter);
    }
}