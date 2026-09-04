
using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class NCMViewModel(IService<NcmDTO> service) : IViewModel<NcmDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new PaginationState() { ItemsPerPage = 15 };

    public async Task<Either<NcmDTO, ErrorDomain>> CreateAsync(NcmDTO dto)
    {
        return await service.CreateAsync(dto);
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(NcmDTO dto)
    {
        return await service.DeleteAsync(dto);
    }

    public Task<Either<NcmDTO, ErrorDomain>> EditAsync(NcmDTO dto)
    {
        return service.UpdateAsync(dto);
    }
    public async Task<Either<NcmDTO, ErrorDomain>> LoadAsync(int id) => await service.GetByIdAsync(id);
    public async ValueTask<GridItemsProviderResult<NcmDTO>> GetDataAsync(GridItemsProviderRequest<NcmDTO> request)
    {
        var baseQuery = await service.GetFilteredQueryableAsync(
            new Model.QueryFilter() { Search = SearchString }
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
                GridItemsProviderResult.From<NcmDTO>([], 0)
            )
        );
    }

    public async Task<Either<IEnumerable<NcmDTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
    {
        return await service.GetAllAsync(filter);
    }
}