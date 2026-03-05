
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public interface IProductBatchAlteringService
{
    Task<Either<IQueryable<Product>, Error>> GetFilteredQueryableAsync(QueryFilter filter);
    ValueTask<Either<List<ProductDTO>, Error>> EditProduct(IEnumerable<ProductDTO> selectedProducts, ProductBatchAlteringDTO productBatchAlteringDTO, bool SelectAll);
    ValueTask<Either<List<ProductDTO>, Error>> EditAllProductsAsync(ProductBatchFilter filter, ProductBatchAlteringDTO productBatchAlteringDTO);
}