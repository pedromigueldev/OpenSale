using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;


namespace OpenSale.ViewModel;

public class StockRequestViewModel(IService<StockRequestDTO> service) : IViewModel<StockRequestDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new PaginationState() { ItemsPerPage = 15 };

    public Task<Either<StockRequestDTO, ErrorDomain>> CreateAsync(StockRequestDTO dto) => service.CreateAsync(dto);
    public Task<Either<bool, ErrorDomain>> DeleteAsync(StockRequestDTO dto) => service.DeleteAsync(dto);
    public Task<Either<StockRequestDTO, ErrorDomain>> EditAsync(StockRequestDTO dto) => service.UpdateAsync(dto);
    public Task<Either<StockRequestDTO, ErrorDomain>> LoadAsync(int id) => service.GetByIdAsync(id);
    public Task<Either<IEnumerable<StockRequestDTO>, ErrorDomain>> SearchAsync(QueryFilter filter) => service.GetAllAsync(filter);
    public Task<Either<bool, ErrorDomain>> RefoudAsync (StockRequestDTO dto) => 
        service is StockRequestService stockRequisitionService 
            ? stockRequisitionService.RefoudAsync(dto)
            : throw new InvalidCastException("Could not access RefoudAsync");
    public async ValueTask<GridItemsProviderResult<StockRequestDTO>> GetDataAsync(GridItemsProviderRequest<StockRequestDTO> request)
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
                GridItemsProviderResult.From<StockRequestDTO>([], 0)
            )
        );
    }
}
