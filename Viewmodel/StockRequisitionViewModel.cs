using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

/// <summary>
/// ViewModel for Stock Requisition management
/// </summary>
public class StockRequisitionViewModel(IService<StockRequisitionDTO> service) : IViewModel<StockRequisitionDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new PaginationState() { ItemsPerPage = 15 };

    public Task<Either<StockRequisitionDTO, Error>> CreateAsync(StockRequisitionDTO dto)
    {
        return service.CreateAsync(dto);
    }

    public Task<Either<IEnumerable<StockRequisitionDTO>, Error>> CreateManyAsync(IEnumerable<StockRequisitionDTO> dto) =>
        service is StockRequisitionService stockRequisitionService 
        ? stockRequisitionService.CreateManyAsync(dto)
        : throw new InvalidCastException("Could not access CreateManyAsync");


    public Task<Either<bool, Error>> DeleteAsync(StockRequisitionDTO dto)
    {
        return service.DeleteAsync(dto);
    }

    public Task<Either<StockRequisitionDTO, Error>> EditAsync(StockRequisitionDTO dto)
    {
        return service.UpdateAsync(dto);
    }

    public async ValueTask<GridItemsProviderResult<StockRequisitionDTO>> GetDataAsync(GridItemsProviderRequest<StockRequisitionDTO> request)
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
                GridItemsProviderResult.From<StockRequisitionDTO>([], 0)
            )
        );
    }

    public Task<Either<StockRequisitionDTO, Error>> LoadAsync(int id) => service.GetByIdAsync(id);

    public Task<Either<IEnumerable<StockRequisitionDTO>, Error>> SearchAsync(QueryFilter filter)
    {
        return service.GetAllAsync(filter);
    }
}
