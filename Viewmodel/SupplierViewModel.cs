using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;


public class SupplierViewModel(IService<SupplierDTO> service) : IViewModel<SupplierDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new () { ItemsPerPage = 10 };

    public async Task<Either<SupplierDTO, Error>> CreateAsync(SupplierDTO dto)
    {
        return await service.CreateAsync(dto);
    }

    public async Task<Either<bool, Error>> DeleteAsync(SupplierDTO dto)
    {
        return await service.DeleteAsync(dto);
    }

    public async Task<Either<SupplierDTO, Error>> EditAsync(SupplierDTO dto)
    {
        return await service.UpdateAsync(dto);
    }

    public async ValueTask<GridItemsProviderResult<SupplierDTO>> GetDataAsync(GridItemsProviderRequest<SupplierDTO> request)
    {
        var baseQuery = await service.GetFilteredQueryableAsync(
            new QueryFilter() { Search = SearchString }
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
            async error => GridItemsProviderResult.From<SupplierDTO>([], 0)
        );
    }

    public async Task<Either<SupplierDTO, Error>> LoadAsync(int id)
    {
        return await service.GetByIdAsync(id);
    }

    public async Task<Either<IEnumerable<SupplierDTO>, Error>> SearchAsync(QueryFilter filter)
    {
        return await service.GetAllAsync(filter);
    }
}

public class SupplierViewModelOld(IService<SupplierDTO> supplierService) : ISupplierViewModel
{
    public string SearchString
    {   get; set
        {
            field = value;
            OnPropertyChanged(nameof(SearchString));
        }
    } = string.Empty;
    public event PropertyChangedEventHandler? PropertyChanged;
    public IQueryable<SupplierDTO>? Entities { get; set; }
    public PaginationState Pagination { get; set; } = new PaginationState() { ItemsPerPage = 10 };
    public async ValueTask<GridItemsProviderResult<SupplierDTO>> GetDataAsync(GridItemsProviderRequest<SupplierDTO> request)
    {
        var baseQuery = await supplierService.GetFilteredQueryableAsync(
            new QueryFilter() { Search = SearchString }
        );

        return await baseQuery.Match(
            async iQueryable =>
            {
                var totalCount = await iQueryable.CountAsync();

                var entities = await iQueryable.ToListAsync();

                // if (DocumentFilter is not null)
                //     clients = clients.Where(e => e.PersonType == DocumentFilter).ToList();

                var cli = request.ApplySorting(entities.AsQueryable())
                    .Skip(request.StartIndex)
                    .Take(request.Count ?? Pagination.ItemsPerPage)
                    .ToList();

                return GridItemsProviderResult.From(cli, totalCount);
            },
            error => Task.FromResult(
                GridItemsProviderResult.From<SupplierDTO>([], 0)
            )
        );
    }
    public async Task<Either<bool, Error>> DeleteAsync(SupplierDTO dto) => await supplierService.DeleteAsync(dto);
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null!)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}