using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Interfaces;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public interface IDataTableGetDataAsync<T> where T : class, IEntity
{
    public IService<T> Service { get; set; }
    public string SearchString { get; set; }
    public PaginationState Pagination { get; set; }
    public async ValueTask<GridItemsProviderResult<T>> GetDataAsync(GridItemsProviderRequest<T> request)
    {
        var baseQuery = await Service.GetFilteredQueryableAsync(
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
                GridItemsProviderResult.From<T>([], 0)
            )
        );
    }
}