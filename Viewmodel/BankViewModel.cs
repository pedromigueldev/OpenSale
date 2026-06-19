
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class BankViewModel(IService<BankDTO> service) : IViewModel<BankDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new () { ItemsPerPage = 10 };

    public Task<Either<BankDTO, Error>> CreateAsync(BankDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, Error>> DeleteAsync(BankDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<BankDTO, Error>> EditAsync(BankDTO dto)
    {
        throw new NotImplementedException();
    }

    public ValueTask<GridItemsProviderResult<BankDTO>> GetDataAsync(GridItemsProviderRequest<BankDTO> request)
    {
        throw new NotImplementedException();
    }

    public Task<Either<BankDTO, Error>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<BankDTO>, Error>> SearchAsync(QueryFilter filter) => service.GetAllAsync(filter);
}