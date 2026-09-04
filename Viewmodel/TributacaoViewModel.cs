using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Interfaces;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public interface IDataTableGetDataAsync<T> where T : BaseDTO
{
    public IService<T> Service { get; set; }
    public string SearchString { get; set; }
    public PaginationState Pagination { get; set; }
    public async ValueTask<GridItemsProviderResult<T>> GetDataAsync(GridItemsProviderRequest<T> request)
    {
        var result = await Service.GetFilteredQueryableAsync(
            new Model.QueryFilter
            {
                Search = SearchString
            });

        return await result.Match(
            async query =>
            {
                var totalCount = await query.CountAsync();

                var items = await request
                    .ApplySorting(query)
                    .Skip(request.StartIndex)
                    .Take(request.Count ?? Pagination.ItemsPerPage)
                    .ToListAsync();

                return GridItemsProviderResult.From(items, totalCount);
            },
            error => Task.FromResult(
                GridItemsProviderResult.From<T>([], 0))
        );
    }
}


public class DataTableGetDataAsync<T> (IService<T> Service) where T : BaseDTO
{
    public string SearchString { get; set; } = "";
    public PaginationState Pagination { get; set; } = new () { ItemsPerPage = 10 };
    public async ValueTask<GridItemsProviderResult<T>> GetDataAsync(GridItemsProviderRequest<T> request)
    {
        var result = await Service.GetFilteredQueryableAsync(
            new Model.QueryFilter
            {
                Search = SearchString
            });

        return await result.Match(
            async query =>
            {
                var totalCount = await query.CountAsync();

                var items = await request
                    .ApplySorting(query)
                    .Skip(request.StartIndex)
                    .Take(request.Count ?? Pagination.ItemsPerPage)
                    .ToListAsync();

                return GridItemsProviderResult.From(items, totalCount);
            },
            error => Task.FromResult(
                GridItemsProviderResult.From<T>([], 0))
        );
    }
}