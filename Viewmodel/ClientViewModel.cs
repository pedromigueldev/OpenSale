using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class ClientViewModel(IService<ClientDTO> service) : IViewModel<ClientDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new () { ItemsPerPage = 10 };

    public async Task<Either<ClientDTO, Error>> CreateAsync(ClientDTO dto)
    {
        return await service.CreateAsync(dto);
    }

    public async Task<Either<bool, Error>> DeleteAsync(ClientDTO dto)
    {
        return await service.DeleteAsync(dto);
    }

    public async Task<Either<ClientDTO, Error>> EditAsync(ClientDTO dto)
    {
        return await service.UpdateAsync(dto);
    }

    public async ValueTask<GridItemsProviderResult<ClientDTO>> GetDataAsync(GridItemsProviderRequest<ClientDTO> request)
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
            error => Task.FromResult(
                GridItemsProviderResult.From<ClientDTO>([], 0)
            )
        );
    }

    public async Task<Either<ClientDTO, Error>> LoadAsync(int id)
    {
        return await service.GetByIdAsync(id);
    }

    public async Task<Either<IEnumerable<ClientDTO>, Error>> SearchAsync(QueryFilter filter)
    {
        return await service.GetAllAsync(filter);
    }
}