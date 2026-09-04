
using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class EncarteViewModel(IService<EncarteDTO> service) : IViewModel<EncarteDTO>
{
    public string SearchString { get; set; } = "";
    public PaginationState Pagination { get; set; } = new () { ItemsPerPage = 10 };

    public async Task<Either<EncarteDTO, ErrorDomain>> CreateAsync(EncarteDTO dto)
    {
        return await service.CreateAsync(dto);
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(EncarteDTO dto)
    {
        return await service.DeleteAsync(dto);
    }

    public async Task<Either<EncarteDTO, ErrorDomain>> EditAsync(EncarteDTO dto)
    {
        return await service.UpdateAsync(dto);
    }

    public async ValueTask<GridItemsProviderResult<EncarteDTO>> GetDataAsync(GridItemsProviderRequest<EncarteDTO> request)
    {
        var baseQuery = await service.GetFilteredQueryableAsync(
            new QueryFilter() { Search = SearchString }
        );

        return await baseQuery.Match(
            async iQueryable =>
            {
                var totalCount = await iQueryable.CountAsync();

                var clients = await iQueryable.ToListAsync();

                var cli = request.ApplySorting(clients.AsQueryable())
                    .Skip(request.StartIndex)
                    .Take(request.Count ?? Pagination.ItemsPerPage)
                    .ToList();

                return GridItemsProviderResult.From(cli, totalCount);
            },
            async error => GridItemsProviderResult.From<EncarteDTO>([], 0)
        );
    }

    public async Task<Either<EncarteDTO, ErrorDomain>> LoadAsync(int id)
    {
        return await service.GetByIdAsync(id);
    }

    public async Task<Either<IEnumerable<EncarteDTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
    {
        return await service.GetAllAsync(filter);
    }
}