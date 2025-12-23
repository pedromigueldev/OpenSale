using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class TaxClassificationViewModel : ITaxClassificationViewModel
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new PaginationState { ItemsPerPage = 15 };

    public Task<Either<TaxClassificationDTO, Error>> CreateAsync(TaxClassificationDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, Error>> DeleteAsync(TaxClassificationDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<TaxClassificationDTO, Error>> EditAsync(TaxClassificationDTO dto)
    {
        throw new NotImplementedException();
    }

    public ValueTask<GridItemsProviderResult<TaxClassificationDTO>> GetDataAsync(GridItemsProviderRequest<TaxClassificationDTO> request)
    {
        throw new NotImplementedException();
    }

    public Task<Either<TaxClassificationDTO, Error>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<TaxClassificationDTO>, Error>> SearchAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }
}