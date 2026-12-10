using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.ViewModel;

/// <summary>
/// ViewModel for StockFlows management
/// </summary>
public class StockFlowsViewModel(IService<StockFlowsDTO> service) : IViewModel<StockFlowsDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new PaginationState() { ItemsPerPage = 15 };

    public async Task<Either<StockFlowsDTO, ErrorDomain>> CreateAsync(StockFlowsDTO dto)
    {
        return await service.CreateAsync(dto);
    }

    public Task<Either<IEnumerable<StockFlowsDTO>, ErrorDomain>> CreateManyAsync(IEnumerable<StockFlowsDTO> dto)
    {
        if (service is StockFlowsService stockFlowsService)
            return stockFlowsService.CreateManyAsync(dto);
        
        throw new InvalidCastException("Could not access CreateManyAsync");
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(StockFlowsDTO dto)
    {
        return await service.DeleteAsync(dto);
    }

    public async Task<Either<StockFlowsDTO, ErrorDomain>> EditAsync(StockFlowsDTO dto)
    {
        return await service.UpdateAsync(dto);
    }

    public async ValueTask<GridItemsProviderResult<StockFlowsDTO>> GetDataAsync(GridItemsProviderRequest<StockFlowsDTO> request)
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
                GridItemsProviderResult.From<StockFlowsDTO>([], 0)
            )
        );
    }

    public Task<Either<StockFlowsDTO, ErrorDomain>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<StockFlowsDTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }
}
