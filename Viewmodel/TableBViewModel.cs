using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class TableBViewModel (IService<TableBDTO> service) : IViewModel<TableBDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new () { ItemsPerPage = 10 };

    public Task<Either<TableBDTO, Error>> CreateAsync(TableBDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, Error>> DeleteAsync(TableBDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<TableBDTO, Error>> EditAsync(TableBDTO dto)
    {
        throw new NotImplementedException();
    }

    public ValueTask<GridItemsProviderResult<TableBDTO>> GetDataAsync(GridItemsProviderRequest<TableBDTO> request)
    {
        throw new NotImplementedException();
    }

    public Task<Either<TableBDTO, Error>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<TableBDTO>, Error>> SearchAsync(QueryFilter filter)
    {
        return await service.GetAllAsync(filter);
    }
}