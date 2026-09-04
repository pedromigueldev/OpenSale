
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class AccountChartRegisterViewModel(IService<AccountChartRegisterDTO> service) : IViewModel<AccountChartRegisterDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new () { ItemsPerPage = 10 };
    public Task<Either<AccountChartRegisterDTO, ErrorDomain>> CreateAsync(AccountChartRegisterDTO dto) =>
        service.CreateAsync(dto);

    public Task<Either<bool, ErrorDomain>> DeleteAsync(AccountChartRegisterDTO dto)  => 
        service.DeleteAsync(dto);
    public Task<Either<AccountChartRegisterDTO, ErrorDomain>> EditAsync(AccountChartRegisterDTO dto) =>
        service.UpdateAsync(dto);

    public ValueTask<GridItemsProviderResult<AccountChartRegisterDTO>> GetDataAsync(GridItemsProviderRequest<AccountChartRegisterDTO> request)
    {
        throw new NotImplementedException();
    }

    public Task<Either<AccountChartRegisterDTO, ErrorDomain>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<AccountChartRegisterDTO>, ErrorDomain>> SearchAsync(QueryFilter filter) =>
        service.GetAllAsync(filter);
}

internal interface ITreeViewViewModel<T>
{
    public Task<Either<IEnumerable<T>, ErrorDomain>> GetDataAsync();
}