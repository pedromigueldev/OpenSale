using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

/// <summary>
/// ViewModel for Stock management
/// </summary>
public class StockViewModel(IService<StockDTO> service) : IViewModel<StockDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new PaginationState() { ItemsPerPage = 15 };

    public async Task<Either<StockDTO, Error>> CreateAsync(StockDTO dto)
    {
        return await service.CreateAsync(dto);
    }

    public async Task<Either<bool, Error>> DeleteAsync(StockDTO dto)
    {
        return await service.DeleteAsync(dto);
    }

    public async Task<Either<StockDTO, Error>> EditAsync(StockDTO dto)
    {
        return await service.UpdateAsync(dto);
    }

    public async ValueTask<GridItemsProviderResult<StockDTO>> GetDataAsync(GridItemsProviderRequest<StockDTO> request)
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
                GridItemsProviderResult.From<StockDTO>([], 0)
            )
        );
    }

    public Task<Either<StockDTO, Error>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<StockDTO>, Error>> SearchAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }
}
