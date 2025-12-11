
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public class BrandService() : IService<BrandDTO>
{
    public Task<Either<BrandDTO, Error>> CreateAsync(BrandDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, Error>> DeleteAsync(BrandDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<BrandDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<BrandDTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<BrandDTO>, Error>> GetFilteredQuerableAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<BrandDTO>, Error>> GetQuerableAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Either<BrandDTO, Error>> UpdateAsync(BrandDTO dto)
    {
        throw new NotImplementedException();
    }
}