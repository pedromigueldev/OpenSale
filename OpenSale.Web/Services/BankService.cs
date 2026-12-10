
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public class BankService(IDbContextFactory<ApiContext> ContextFactory, ILogger<AccountChartRegisterService> Logger) : IService<BankDTO>
{
    public Task<Either<BankDTO, ErrorDomain>> CreateAsync(BankDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(BankDTO dto)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<BankDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Banks.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                Guid searchGuid = Guid.Empty;
                bool isGuid = Guid.TryParse(filter.Search, out searchGuid);

                query = query.Where(a => a.Code.Contains(filter.Search) || a.Name.Contains(filter.Search) || isGuid && a.Id == searchGuid);
            }

            var registers = query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(Bank), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(Bank), property.Type);

                registers = (IQueryable<Bank>)method.Invoke(null, [registers, selector])!;
            }

            return await registers
                .Select(a => a.ModelToDTO())
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing banks.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all banks");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<BankDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<BankDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<BankDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Either<BankDTO, ErrorDomain>> UpdateAsync(BankDTO dto)
    {
        throw new NotImplementedException();
    }
}