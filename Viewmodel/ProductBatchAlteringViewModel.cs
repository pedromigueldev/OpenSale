using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class ProductBatchAlteringViewModel(IProductBatchAlteringService service) : IProductBatchAlteringViewModel
{
    public bool SelectAll { get; set; }
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new PaginationState() { ItemsPerPage = 20 };
    public List<SimilarDTO> Similars { get; set; } = [];

    public async ValueTask<GridItemsProviderResult<ProductDTO>> GetFilteredDataAsync(
        GridItemsProviderRequest<Product> request,
        ProductBatchFilter filter)
    {
        var baseQuery = await service.GetFilteredQueryableAsync(
            new QueryFilter() { Search = SearchString }
        );

        return await baseQuery.Match(
            async iQueryable =>
            {
                if (filter.TaxClassificationDTO?.Id is Guid taxId && taxId != Guid.Empty)
                    iQueryable = iQueryable.Where(x => x.TaxClassificationId == taxId);

                if (filter.NcmDTO?.Id is Guid ncmId && ncmId != Guid.Empty)
                    iQueryable = iQueryable.Where(x => x.NCMId == ncmId);

                if (filter.CESTDTO?.Id is Guid cestId && cestId != Guid.Empty)
                    iQueryable = iQueryable.Where(x => x.CestId == cestId);

                if (filter.SectionDTO?.Id is Guid sectionId && sectionId != Guid.Empty)
                    iQueryable = iQueryable.Where(x => x.SectionId == sectionId);

                if (filter.GroupDTO?.Id is Guid groupId && groupId != Guid.Empty)
                    iQueryable = iQueryable.Where(x => x.GroupId == groupId);

                if (filter.SubgroupDTO?.Id is Guid subgroupId && subgroupId != Guid.Empty)
                    iQueryable = iQueryable.Where(x => x.SubgroupId == subgroupId);

                var totalCount = await iQueryable.CountAsync();

                var items = await request
                    .ApplySorting(iQueryable.Include(p => p.Similar))
                    .Skip(request.StartIndex)
                    .Take(request.Count ?? Pagination.ItemsPerPage)
                    .Select(p => Product.ModelToDTO(p))
                    .ToListAsync();

                return GridItemsProviderResult.From(items, totalCount);
            },
            async error => GridItemsProviderResult.From<ProductDTO>([], 0)
        );
    }

    public async ValueTask<Either<List<ProductDTO>, ErrorDomain>> ProductBatchEdit(IEnumerable<ProductDTO> selectedProducts, ProductBatchAlteringDTO productBatchAlteringDTO)
    {
        return await service.EditProduct(selectedProducts, productBatchAlteringDTO, false);
    }

    public async ValueTask<Either<List<ProductDTO>, ErrorDomain>> ProductBatchEditAllAsync(ProductBatchFilter filter, ProductBatchAlteringDTO productBatchAlteringDTO)
    {
        return await service.EditAllProductsAsync(filter, productBatchAlteringDTO);
    }
}