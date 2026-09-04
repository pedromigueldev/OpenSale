using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class CurrentAccountViewModel(IService<CurrentAccountDTO> service) : IViewModel<CurrentAccountDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; }  = new () { ItemsPerPage  = 10 };

    public Task<Either<CurrentAccountDTO, ErrorDomain>> CreateAsync(CurrentAccountDTO dto) => service.CreateAsync(dto);

    public Task<Either<bool, ErrorDomain>> DeleteAsync(CurrentAccountDTO dto) => service.DeleteAsync(dto);

    public Task<Either<CurrentAccountDTO, ErrorDomain>> EditAsync(CurrentAccountDTO dto) => service.UpdateAsync(dto);

    public async ValueTask<GridItemsProviderResult<CurrentAccountDTO>> GetDataAsync(GridItemsProviderRequest<CurrentAccountDTO> request)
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
                GridItemsProviderResult.From<CurrentAccountDTO>([], 0)
            )
        );
    }

    public Task<Either<CurrentAccountDTO, ErrorDomain>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<CurrentAccountDTO>, ErrorDomain>> SearchAsync(QueryFilter filter) => service.GetAllAsync(filter);
}