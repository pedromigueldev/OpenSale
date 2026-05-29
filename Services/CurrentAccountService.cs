using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public class CurrentAccountService(IDbContextFactory<ApiContext> ContextFactory, ILogger<AccountChartRegisterService> Logger) : IService<CurrentAccountDTO>
{
    public async Task<Either<CurrentAccountDTO, Error>> CreateAsync(CurrentAccountDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var register = dto.DTOToModel();

            if (register.Type == CurrentAccountType.BANCARIA)
            {
                var regs = await _context.CurrentAccounts.AsNoTracking()
                    .Where(e => e.BankId == register.BankId )
                    .AnyAsync(e => e.Account == register.Account);

                if (regs)
                    return new Error("CurrentAccount.Create", "Conta com o mesmo banco e agencia no sistema exite...");
            }

            await _context.CurrentAccounts.AddAsync(register);
            await _context.SaveChangesAsync();
            return register.ModelToDTO();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating current account");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating current account: {dto}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> DeleteAsync(CurrentAccountDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.CurrentAccounts.FindAsync(dto.Id);
            if (entity == null) return Error.NotFound;

            _context.CurrentAccounts.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting current account {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting current account {}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<CurrentAccountDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.CurrentAccounts.Include(e => e.Store).AsQueryable().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                Guid searchGuid = Guid.Empty;
                bool isGuid = Guid.TryParse(filter.Search, out searchGuid);

                query = query.Where(a =>
                    !string.IsNullOrWhiteSpace(a.Account) ? a.Account!.Contains(filter.Search) : false ||
                    a.Name.Contains(filter.Search) ||
                    a.ShortId.ToString().Contains(filter.Search) ||
                    (isGuid && a.Id.Equals(searchGuid))
                );
            }

            query = filter.HasFK switch {
                Filter<StoreDTO>(var Id) => query.Where(p => p.StoreId == Id),
                _ => query.Where((p) => false)
            };

            var registers = query
                .Include(a => a.Bank)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(CurrentAccount), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(CurrentAccount), property.Type);

                registers = (IQueryable<CurrentAccount>)method.Invoke(null, [registers, selector])!;
            }

            return await registers
                .Select(a => a.ModelToDTO())
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing account current accounts.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all account current accounts");
            return Error.UnknownError;
        }
    }

    public Task<Either<CurrentAccountDTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<CurrentAccountDTO>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.CurrentAccounts
                .Include(a => a.Bank)
                .Include(a => a.Store)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(a =>
                    a.Name.Contains(filter.Search) ||
                    a.Type.ToString().Contains(filter.Search) ||
                    (!string.IsNullOrEmpty(a.Agency) && a.Agency.Contains(filter.Search)) ||
                    (!string.IsNullOrEmpty(a.Account) && a.Account.Contains(filter.Search)) || 
                    (a.Bank != null && a.Bank.Name.Contains(filter.Search)) ||
                    (a.Bank != null && a.Bank.Code.Contains(filter.Search))
                );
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

    public async Task<Either<IQueryable<CurrentAccountDTO>, Error>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Either<CurrentAccountDTO, Error>> UpdateAsync(CurrentAccountDTO dto)
    {
        throw new NotImplementedException();
    }
}