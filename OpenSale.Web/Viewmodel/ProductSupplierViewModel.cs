using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.ViewModel;

public class ProductSupplierViewModel (IService<ProductSupplierDTO> service) : IViewModel<ProductSupplierDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new () { ItemsPerPage = 10 };

    public Task<Either<ProductSupplierDTO, ErrorDomain>> CreateAsync(ProductSupplierDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(ProductSupplierDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<ProductSupplierDTO, ErrorDomain>> EditAsync(ProductSupplierDTO dto)
    {
        throw new NotImplementedException();
    }

    public async ValueTask<GridItemsProviderResult<ProductSupplierDTO>> GetDataAsync(GridItemsProviderRequest<ProductSupplierDTO> request)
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
            async error => GridItemsProviderResult.From<ProductSupplierDTO>([], 0)
        );
    }

    public Task<Either<ProductSupplierDTO, ErrorDomain>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<ProductSupplierDTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }
}