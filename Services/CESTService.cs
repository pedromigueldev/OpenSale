
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public class CESTService(IDbContextFactory<ApiContext> ContextFactory, ILogger<BrandService> Logger) : IService<CESTDTO>
{
    public Task<Either<CESTDTO, Error>> CreateAsync(CESTDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, Error>> DeleteAsync(CESTDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<CESTDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<CESTDTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<CESTDTO>, Error>> GetFilteredQuerableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Cest.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    (c.Description != null && c.Description.Trim().ToLower().Contains(filter.Search.Trim().ToLower()))
                );
            }
            return Left(query.Select(c => CEST.ModelToDTO(c)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable CESTs.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all CESTs");
            return Error.UnknownError;
        }
    }

    public Task<Either<IQueryable<CESTDTO>, Error>> GetQuerableAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Either<CESTDTO, Error>> UpdateAsync(CESTDTO dto)
    {
        throw new NotImplementedException();
    }
}