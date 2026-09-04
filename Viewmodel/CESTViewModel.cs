using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class CESTViewModel(IService<CESTDTO> service) : IViewModel<CESTDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new PaginationState
    {
        ItemsPerPage = 10
    };

    public Task<Either<CESTDTO, ErrorDomain>> CreateAsync(CESTDTO dto)
    {
        return service.CreateAsync(dto);
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(CESTDTO dto)
    {
        return service.DeleteAsync(dto);
    }

    public Task<Either<CESTDTO, ErrorDomain>> EditAsync(CESTDTO dto)
    {
        return service.UpdateAsync(dto);
    }

    public async ValueTask<GridItemsProviderResult<CESTDTO>> GetDataAsync(GridItemsProviderRequest<CESTDTO> request)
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
                GridItemsProviderResult.From<CESTDTO>([], 0)
            )
        );
    }

    public Task<Either<CESTDTO, ErrorDomain>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<CESTDTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
    {
        return await service.GetAllAsync(filter);
    }
}