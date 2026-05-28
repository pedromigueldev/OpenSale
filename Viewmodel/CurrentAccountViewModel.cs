using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class CurrentAccountViewModel : IViewModel<CurrentAccountDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; }  = new () { ItemsPerPage  = 10 };

    public Task<Either<CurrentAccountDTO, Error>> CreateAsync(CurrentAccountDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, Error>> DeleteAsync(CurrentAccountDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<CurrentAccountDTO, Error>> EditAsync(CurrentAccountDTO dto)
    {
        throw new NotImplementedException();
    }

    public ValueTask<GridItemsProviderResult<CurrentAccountDTO>> GetDataAsync(GridItemsProviderRequest<CurrentAccountDTO> request)
    {
        throw new NotImplementedException();
    }

    public Task<Either<CurrentAccountDTO, Error>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<CurrentAccountDTO>, Error>> SearchAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }
}