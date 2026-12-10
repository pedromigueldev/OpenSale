using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Web.DTO;
using OpenSale.Web.Services;

namespace OpenSale.Web.ViewModel;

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
                GridItemsProviderResult.From<T>([], 0))
        );
    }
}


public class DataTableGetDataAsync<T>(IService<T> service) : IComponent, IDisposable
    where T : BaseDTO
{
    public ISite? Site
    {
        get => null;
        set { }
    }

    public event EventHandler? Disposed;

    public void Dispose()
    {
        Disposed?.Invoke(this, EventArgs.Empty);
    }

    public string SearchString { get; set; } = string.Empty;

    public PaginationState Pagination { get; set; } = new()
    {
        ItemsPerPage = 10
    };

    public async ValueTask<GridItemsProviderResult<T>> GetDataAsync(
        GridItemsProviderRequest<T> request)
    {
        var result = await service.GetFilteredQueryableAsync(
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
            _ => Task.FromResult(
                GridItemsProviderResult.From<T>([], 0)));
    }
}
