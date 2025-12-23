using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public class TaxClassificationService : IService<TaxClassificationDTO>
{
    public Task<Either<TaxClassificationDTO, Error>> CreateAsync(TaxClassificationDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, Error>> DeleteAsync(TaxClassificationDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<TaxClassificationDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<TaxClassificationDTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<TaxClassificationDTO>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<TaxClassificationDTO>, Error>> GetQuerableAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Either<TaxClassificationDTO, Error>> UpdateAsync(TaxClassificationDTO dto)
    {
        throw new NotImplementedException();
    }
}