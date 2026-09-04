using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

/// <summary>
/// ViewModel for Stock management
/// </summary>
public class StockViewModel(IService<StockLocationDTO> service) : IViewModel<StockLocationDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new PaginationState() { ItemsPerPage = 15 };

    public async Task<Either<StockLocationDTO, ErrorDomain>> CreateAsync(StockLocationDTO dto)
    {
        return await service.CreateAsync(dto);
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(StockLocationDTO dto)
    {
        return await service.DeleteAsync(dto);
    }

    public async Task<Either<StockLocationDTO, ErrorDomain>> EditAsync(StockLocationDTO dto)
    {
        return await service.UpdateAsync(dto);
    }

    public async ValueTask<GridItemsProviderResult<StockLocationDTO>> GetDataAsync(GridItemsProviderRequest<StockLocationDTO> request)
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
                GridItemsProviderResult.From<StockLocationDTO>([], 0)
            )
        );
    }

    public async Task<Either<StockLocationDTO, ErrorDomain>> LoadAsync(int id) => await service.GetByIdAsync(id);

    public async Task<Either<IEnumerable<StockLocationDTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
    {
        return await service.GetAllAsync(filter);
    }
}
