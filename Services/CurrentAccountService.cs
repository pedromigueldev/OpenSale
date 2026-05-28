using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public class CurrentAccountService : IService<CurrentAccountDTO>
{
    public Task<Either<CurrentAccountDTO, Error>> CreateAsync(CurrentAccountDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, Error>> DeleteAsync(CurrentAccountDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<CurrentAccountDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<CurrentAccountDTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<CurrentAccountDTO>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<CurrentAccountDTO>, Error>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Either<CurrentAccountDTO, Error>> UpdateAsync(CurrentAccountDTO dto)
    {
        throw new NotImplementedException();
    }
}