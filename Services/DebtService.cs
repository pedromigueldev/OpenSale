using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public class DebtService (
    IDbContextFactory<ApiContext> ContextFactory,
     ILogger<DebtService> Logger
) : IService<DebtDTO>
{
    public Task<Either<DebtDTO, Error>> CreateAsync(DebtDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, Error>> DeleteAsync(DebtDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<DebtDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<DebtDTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<DebtDTO>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Debt
                .Include(a => a.Supplier)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var searchTerm = filter.Search?.Trim().ToUpperInvariant(); // Normaliza uma vez
                if (!string.IsNullOrEmpty(searchTerm)) {
                    query = query.Where(a =>
                        a.DocumentNumber.ToUpper().Contains(searchTerm) ||
                        a.ShortId.ToString().ToUpper().Contains(searchTerm) ||
                        a.Id.ToString().ToUpper().Contains(searchTerm)
                    );
                }

            }
            return Left(query.Select(a => a.ModelToDTO()));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable current account.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all current account");
            return Error.UnknownError;
        }
    }

    public Task<Either<IQueryable<DebtDTO>, Error>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Either<DebtDTO, Error>> UpdateAsync(DebtDTO dto)
    {
        throw new NotImplementedException();
    }
}