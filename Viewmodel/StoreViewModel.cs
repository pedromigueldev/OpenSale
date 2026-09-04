using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class StoreViewModel(IService<StoreDTO> service) : IViewModel<StoreDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public IQueryable<StoreDTO>? Entities { get; set; }
    public PaginationState Pagination { get; set; } = new PaginationState() { ItemsPerPage = 10 };
    public async ValueTask<GridItemsProviderResult<StoreDTO>> GetDataAsync(GridItemsProviderRequest<StoreDTO> request)
    {
        var baseQuery = await service.GetFilteredQueryableAsync(
            new QueryFilter() { Search = SearchString }
        );

        return await baseQuery.Match(
            async iQueryable =>
            {
                var totalCount = await iQueryable.CountAsync();

                var entities = await iQueryable.ToListAsync();

                var cli = request.ApplySorting(entities.AsQueryable())
                    .Skip(request.StartIndex)
                    .Take(request.Count ?? Pagination.ItemsPerPage)
                    .ToList();

                return GridItemsProviderResult.From(cli, totalCount);
            },
            error => Task.FromResult(
                GridItemsProviderResult.From<StoreDTO>([], 0)
            )
        );
    }
    public async Task<Either<bool, ErrorDomain>> DeleteAsync(StoreDTO dto) => await service.DeleteAsync(dto);

    public async Task<Either<StoreDTO, ErrorDomain>> CreateAsync(StoreDTO dto)
    {
        return await service.CreateAsync(dto);
    }

    public async Task<Either<StoreDTO, ErrorDomain>> EditAsync(StoreDTO dto)
    {
        return await service.UpdateAsync(dto);
    }

    public async Task<Either<IEnumerable<StoreDTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
    {
        return await service.GetAllAsync(filter);
    }

    public async Task<Either<StoreDTO, ErrorDomain>> LoadAsync(int id)
    {
        return await service.GetByIdAsync(id);
    }
}