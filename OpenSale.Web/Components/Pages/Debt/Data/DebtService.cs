using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public class DebtService (
    IDbContextFactory<ApiContext> ContextFactory,
     ILogger<DebtService> Logger,
    UserManager<User> userManager,
    IHttpContextAccessor httpContextAccessor
) : IService<DebtDTO>
{
    public async Task<User?> GetCurrentUserAsync()
    {
        var principal = httpContextAccessor.HttpContext?.User;

        if (principal == null)
            return null;

        return await userManager.GetUserAsync(principal);
    }
    public async Task<Either<DebtDTO, ErrorDomain>> CreateAsync(DebtDTO dto)
    {
        try
        {
            await using var context = await ContextFactory.CreateDbContextAsync();
            var exists = await context.Debt
                .AsNoTracking()
                .AnyAsync(d =>
                    d.SupplierId == dto.SupplierId 
                    && d.DocumentNumber == dto.Document 
                    && d.Situation != DebtSituation.CANCELADO 
                    && d.Situation != DebtSituation.LIQUIDADO);

            if (exists)
            {
                return new ErrorDomain(
                    "DebtService.Create",
                    "Já existe uma conta a pagar para este fornecedor com este número de documento.");
            }

            var register = dto.DTOToModel();

            var user = await GetCurrentUserAsync();
            register.CreatedByUser = user switch
            {
                null => throw new InvalidOperationException("Invalid user"),
                var a => a.NormalizedUserName
            };
            register.RemainingBalance = register.Amount;

            await context.Debt.AddAsync(register);
            await context.SaveChangesAsync();
            return register.ModelToDTO();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating debt");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating debt: {@dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(DebtDTO dto)
    {
        try
        {
            await using var context = await ContextFactory.CreateDbContextAsync();
            var debt = await context.Debt
                .FirstOrDefaultAsync(d => d.Id == dto.Id);

            if (debt == null)
                return new ErrorDomain(
                    "DebtService.Cancel",
                    "Conta a pagar não encontrada.");

            if (debt.Situation == DebtSituation.LIQUIDADO)
                return new ErrorDomain(
                    "DebtService.Cancel",
                    "Contas liquidadas não podem ser canceladas.");

            if (debt.Situation == DebtSituation.CANCELADO)
                return new ErrorDomain(
                    "DebtService.Cancel",
                    "Esta conta já está cancelada.");

            debt.Situation = DebtSituation.CANCELADO;
            await context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error cancelling debt");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error cancelling debt: {@dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<IEnumerable<DebtDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<DebtDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<DebtDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Debt
                .Include(a => a.Supplier)
                .Include(a => a.Store)
                .Include(a => a.AccountChartRegister)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var searchTerm = filter.Search?.Trim().ToUpperInvariant();
                if (!string.IsNullOrEmpty(searchTerm)) {
                    query = query.Where(a =>
                        a.Description.ToUpper().Contains(searchTerm) ||
                        a.DocumentNumber.ToUpper().Contains(searchTerm) ||
                        a.ShortId.ToString().ToUpper().Contains(searchTerm) ||
                        a.Id.ToString().ToUpper().Contains(searchTerm)
                    );
                }

            } else query = query.Where (a => a.Situation != DebtSituation.CANCELADO && a.Situation != DebtSituation.LIQUIDADO);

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

    public Task<Either<IQueryable<DebtDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<DebtDTO, ErrorDomain>> UpdateAsync(DebtDTO dto)
    {
        try
        {
            await using var context = await ContextFactory.CreateDbContextAsync();

            var debt = await context.Debt
                .FirstOrDefaultAsync(d => d.Id == dto.Id);

            if (debt == null)
                return new ErrorDomain(
                    "DebtService.Update",
                    "Conta a pagar não encontrada.");

            if (debt.Situation == DebtSituation.CANCELADO)
            {
                return new ErrorDomain(
                    "DebtService.Update",
                    "Contas canceladas não podem ser alteradas.");
            }

            var duplicatedDocument = await context.Debt
                .AsNoTracking()
                .AnyAsync(d =>
                    d.Id != dto.Id &&
                    d.SupplierId == dto.SupplierId &&
                    d.DocumentNumber == dto.Document);

            if (duplicatedDocument)
                return new ErrorDomain(
                    "DebtService.Update",
                    "Já existe uma conta a pagar para este fornecedor com este número de documento.");

            debt.SupplierId = dto.SupplierId;
            debt.StoreId = dto.StoreId;
            debt.IssueDate = dto.IssueDate;
            debt.DueDate = dto.DueDate;
            debt.Amount = dto.Amount;
            debt.DocumentNumber = dto.Document;
            debt.Observation = dto.Observation;
            debt.Description = dto.Description;
            debt.AccountChartRegisterId =
                dto.AccountChartRegisterId == Guid.Empty
                    ? null
                    : dto.AccountChartRegisterId;

            // debt.RemainingBalance = debt.Amount;
            await context.SaveChangesAsync();
            return debt.ModelToDTO();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating debt");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating debt: {@dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }
}