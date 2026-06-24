using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class DebtViewModel ( IService<DebtDTO> service) : IViewModel<DebtDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new () { ItemsPerPage = 10 };

    public Task<Either<DebtDTO, Error>> CreateAsync(DebtDTO dto)
    {
        return service.CreateAsync(dto);
    }

    public Task<Either<bool, Error>> DeleteAsync(DebtDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<DebtDTO, Error>> EditAsync(DebtDTO dto)
    {
        throw new NotImplementedException();
    }

    public async ValueTask<GridItemsProviderResult<DebtDTO>> GetDataAsync(GridItemsProviderRequest<DebtDTO> request)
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
                GridItemsProviderResult.From<DebtDTO>([], 0)
            )
        );
    }

    public Task<Either<DebtDTO, Error>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<DebtDTO>, Error>> SearchAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }
}