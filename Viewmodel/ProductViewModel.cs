using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class ProductViewModel(IService<ProductDTO> service) : IProductViewModel
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new PaginationState() { ItemsPerPage = 10 };

    public async Task<Either<ProductDTO, Error>> CreateAsync(ProductDTO dto)
    {
        return await service.CreateAsync(dto);
    }

    public Task<Either<bool, Error>> DeleteAsync(ProductDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<ProductDTO, Error>> EditAsync(ProductDTO dto)
    {
        throw new NotImplementedException();
    }

    public async ValueTask<GridItemsProviderResult<ProductDTO>> GetDataAsync(GridItemsProviderRequest<ProductDTO> request)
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
            async error => GridItemsProviderResult.From<ProductDTO>([], 0)
        );
    }

    public Task<Either<ProductDTO, Error>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<ProductDTO>, Error>> SearchAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }
}