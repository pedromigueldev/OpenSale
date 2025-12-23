using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public class ProductService : IService<ProductDTO>
{
    public Task<Either<ProductDTO, Error>> CreateAsync(ProductDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, Error>> DeleteAsync(ProductDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<ProductDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<ProductDTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<ProductDTO>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<ProductDTO>, Error>> GetQuerableAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Either<ProductDTO, Error>> UpdateAsync(ProductDTO dto)
    {
        throw new NotImplementedException();
    }
}