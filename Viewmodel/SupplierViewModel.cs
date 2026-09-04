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

    public async Task<Either<SupplierDTO, ErrorDomain>> CreateAsync(SupplierDTO dto)
    {
        return await service.CreateAsync(dto);
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(SupplierDTO dto)
    {
        return await service.DeleteAsync(dto);
    }

    public async Task<Either<SupplierDTO, ErrorDomain>> EditAsync(SupplierDTO dto)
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

    public async Task<Either<SupplierDTO, ErrorDomain>> LoadAsync(int id)
    {
        return await service.GetByIdAsync(id);
    }

    public async Task<Either<IEnumerable<SupplierDTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
    {
        return await service.GetAllAsync(filter);
    }
}