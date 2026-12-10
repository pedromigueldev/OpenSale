using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenSale.Web.Components.Pages.Store.Data;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Extensions;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public class CurrentAccountService(IDbContextFactory<ApiContext> ContextFactory, ILogger<AccountChartRegisterService> Logger) : IService<CurrentAccountDTO>
{
    public async Task<Either<CurrentAccountDTO, ErrorDomain>> CreateAsync(CurrentAccountDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var register = dto.DTOToModel();

            if (register.Type == CurrentAccountType.BANCARIA && !string.IsNullOrEmpty(register.Agency))
            {
                var regs = await _context.CurrentAccounts.AsNoTracking()
                    .Where(e => e.BankId == register.BankId )
                    .AnyAsync(e => e.Agency == register.Agency);

                if (regs)
                    return new ErrorDomain("CurrentAccount.Create", "Há conta com o mesmo banco e agencia no sistema...");
            }

            await _context.CurrentAccounts.AddAsync(register);
            await _context.SaveChangesAsync();
            return register.ModelToDTO();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating current account");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating current account: {dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(CurrentAccountDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.CurrentAccounts.FindAsync(dto.Id);
            if (entity == null) return ErrorDomain.NotFound;

            _context.CurrentAccounts.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting current account {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting current account {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<CurrentAccountDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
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

            if (!filter.HasFKs.IsNullOrEmpty())
            {
                query = query.HasFks(filter.HasFKs, e => e switch
                    {
                        Filter<StoreDTO>(var Id) => ("StoreId", Id),
                        _ => throw new InvalidCastException()
                    });
            }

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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all account current accounts");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<CurrentAccountDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<CurrentAccountDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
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
                var searchTerm = filter.Search?.Trim().ToUpperInvariant(); // Normaliza uma vez
                if (!string.IsNullOrEmpty(searchTerm)) {
                    query = query.Where(a =>
                        a.Name.ToUpper().Contains(searchTerm) ||
                        a.Type.ToString().ToUpper().Contains(searchTerm) ||
                        (a.Agency != null && a.Agency.ToUpper().Contains(searchTerm)) ||
                        (a.Account != null && a.Account.ToUpper().Contains(searchTerm)) ||
                        (a.Bank != null && a.Bank.Name.ToUpper().Contains(searchTerm)) ||
                        (a.Bank != null && a.Bank.Code.ToUpper().Contains(searchTerm))
                    );
                }

            }
            return Left(query.Select(a => a.ModelToDTO()));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable current account.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all current account");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IQueryable<CurrentAccountDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<CurrentAccountDTO, ErrorDomain>> UpdateAsync(CurrentAccountDTO dto)
    {
        try
        {
            using var context = await ContextFactory.CreateDbContextAsync();
            var entity = await context.CurrentAccounts.Include(e => e.Store).Include(e => e.Bank).FirstOrDefaultAsync(e => e.Id == dto.Id);
            if (entity is null)
            if (entity == null)
                return ErrorDomain.NotFound;
            
            if (entity.Type == CurrentAccountType.CAIXA && entity.StoreId != dto.StoreId)
                return new ErrorDomain("CurrentAccount.Update", "Não é possivel editar loja de um caixa");
            if (entity.Type == CurrentAccountType.BANCARIA && entity.BankId != dto.BankId)
                return new ErrorDomain("CurrentAccount.Update", "Não é possivel editar banco de uma conta");

            entity.SetFromDTO(dto);
            await context.SaveChangesAsync();
            return entity.ModelToDTO();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating current account {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating current account {}", dto);
            return ErrorDomain.UnknownError;
        }
    }
}