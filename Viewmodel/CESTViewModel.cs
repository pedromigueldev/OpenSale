using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class CESTViewModel(IService<CESTDTO> service) : ICESTViewModel
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new PaginationState
    {
        ItemsPerPage = 10
    };

    public Task<Either<CESTDTO, Error>> CreateAsync(CESTDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, Error>> DeleteAsync(CESTDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<CESTDTO, Error>> EditAsync(CESTDTO dto)
    {
        throw new NotImplementedException();
    }

    public async ValueTask<GridItemsProviderResult<CESTDTO>> GetDataAsync(GridItemsProviderRequest<CESTDTO> request)
    {
         var baseQuery = await service.GetFilteredQuerableAsync(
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
                GridItemsProviderResult.From<CESTDTO>([], 0)
            )
        );
    }
}