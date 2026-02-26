using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class TaxClassificationViewModel(IService<TaxClassificationDTO> service) : IViewModel<TaxClassificationDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new PaginationState { ItemsPerPage = 15 };

    public async Task<Either<TaxClassificationDTO, Error>> CreateAsync(TaxClassificationDTO dto)
    {
        return await service.CreateAsync(dto);
    }

    public async Task<Either<bool, Error>> DeleteAsync(TaxClassificationDTO dto)
    {
        return await service.DeleteAsync(dto);
    }

    public async Task<Either<TaxClassificationDTO, Error>> EditAsync(TaxClassificationDTO dto)
    {
        return await service.UpdateAsync(dto);
    }

    public async ValueTask<GridItemsProviderResult<TaxClassificationDTO>> GetDataAsync(GridItemsProviderRequest<TaxClassificationDTO> request)
    {
        var baseQuery = await service.GetFilteredQueryableAsync(
            new QueryFilter() { Search = SearchString }
        );

        return await baseQuery.Match(
            async iQueryable =>
            {
                var totalCount = await iQueryable.CountAsync();
                var entities = await iQueryable.ToListAsync();
                var entity = request.ApplySorting(entities.AsQueryable())
                    .Skip(request.StartIndex)
                    .Take(request.Count ?? Pagination.ItemsPerPage)
                    .ToList();

                return GridItemsProviderResult.From(entity, totalCount);
            },
            error => Task.FromResult(
                GridItemsProviderResult.From<TaxClassificationDTO>([], 0)
            )
        );
    }

    public Task<Either<TaxClassificationDTO, Error>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<TaxClassificationDTO>, Error>> SearchAsync(QueryFilter filter)
    {
        return await service.GetAllAsync(filter);
    }
}