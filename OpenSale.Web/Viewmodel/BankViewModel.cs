
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.ViewModel;

public class BankViewModel(IService<BankDTO> service) : IViewModel<BankDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new () { ItemsPerPage = 10 };

    public Task<Either<BankDTO, ErrorDomain>> CreateAsync(BankDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(BankDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<BankDTO, ErrorDomain>> EditAsync(BankDTO dto)
    {
        throw new NotImplementedException();
    }

    public ValueTask<GridItemsProviderResult<BankDTO>> GetDataAsync(GridItemsProviderRequest<BankDTO> request)
    {
        throw new NotImplementedException();
    }

    public Task<Either<BankDTO, ErrorDomain>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<BankDTO>, ErrorDomain>> SearchAsync(QueryFilter filter) => service.GetAllAsync(filter);
}