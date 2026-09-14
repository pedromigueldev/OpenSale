
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public interface IProductBatchAlteringService
{
    Task<Either<IQueryable<Product>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter);
    ValueTask<Either<List<ProductDTO>, ErrorDomain>> EditProduct(IEnumerable<ProductDTO> selectedProducts, ProductBatchAlteringDTO productBatchAlteringDTO, bool SelectAll);
    ValueTask<Either<List<ProductDTO>, ErrorDomain>> EditAllProductsAsync(ProductBatchFilter filter, ProductBatchAlteringDTO productBatchAlteringDTO);
}