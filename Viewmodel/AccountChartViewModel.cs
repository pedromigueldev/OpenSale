
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class AccountChartRegisterViewModel(IService<MarketingDTO> service) : IViewModel<AccountChartRegisterDTO>
{
    private readonly IService<MarketingDTO> _service = service;
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new () { ItemsPerPage = 10 };
    public Task<Either<AccountChartRegisterDTO, Error>> CreateAsync(AccountChartRegisterDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, Error>> DeleteAsync(AccountChartRegisterDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<AccountChartRegisterDTO, Error>> EditAsync(AccountChartRegisterDTO dto)
    {
        throw new NotImplementedException();
    }

    public ValueTask<GridItemsProviderResult<AccountChartRegisterDTO>> GetDataAsync(GridItemsProviderRequest<AccountChartRegisterDTO> request)
    {
        throw new NotImplementedException();
    }

    public Task<Either<AccountChartRegisterDTO, Error>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<AccountChartRegisterDTO>, Error>> SearchAsync(QueryFilter filter)
    {
        return new List<AccountChartRegisterDTO>();
    }
}

internal interface ITreeViewViewModel<T>
{
    public Task<Either<IEnumerable<T>, Error>> GetDataAsync();
}