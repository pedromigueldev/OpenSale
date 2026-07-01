using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.ViewModel;

namespace OpenSale.Services;

public class PaymentService (
    IDbContextFactory<ApiContext> ContextFactory,
    ILogger<PaymentService> Logger,
    UserManager<IdentityUser> userManager,
    IHttpContextAccessor httpContextAccessor
) : IService<PaymentDTO>
{
    public async Task<IdentityUser?> GetCurrentUserAsync()
    {
        var principal = httpContextAccessor.HttpContext?.User;

        if (principal == null)
            return null;

        return await userManager.GetUserAsync(principal);
    }

    public async Task<Either<PaymentDTO, Error>> CreateAsync(PaymentDTO dto)
    {
        try
        {
            await using var context = await ContextFactory.CreateDbContextAsync();
            
            var exists = await context.Payment
                .AsNoTracking()
                .AnyAsync(p =>
                    p.ClientId == dto.ClientId 
                    && p.DocumentNumber == dto.Document 
                    && p.Situation != DebtSituation.CANCELADO 
                    && p.Situation != DebtSituation.LIQUIDADO);

            if (exists)
            {
                return new Error(
                    "PaymentService.Create",
                    "Já existe uma conta a receber para este cliente com este número de documento.");
            }

            var register = dto.DTOToModel();

            var user = await GetCurrentUserAsync();
            register.CreatedByUser = user switch
            {
                null => throw new InvalidOperationException("Invalid user"),
                var a => a.NormalizedUserName
            };
            register.RemainingBalance = register.Amount;

            await context.Payment.AddAsync(register);
            await context.SaveChangesAsync();
            return register.ModelToDTO();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating payment");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating payment: {@dto}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> DeleteAsync(PaymentDTO dto)
    {
        try
        {
            await using var context = await ContextFactory.CreateDbContextAsync();
            var payment = await context.Payment
                .FirstOrDefaultAsync(p => p.Id == dto.Id);

            if (payment == null)
                return new Error(
                    "PaymentService.Cancel",
                    "Conta a receber não encontrada.");

            if (payment.Situation == DebtSituation.LIQUIDADO)
                return new Error(
                    "PaymentService.Cancel",
                    "Contas liquidadas não podem ser canceladas.");

            if (payment.Situation == DebtSituation.CANCELADO)
                return new Error(
                    "PaymentService.Cancel",
                    "Esta conta já está cancelada.");

            payment.Situation = DebtSituation.CANCELADO;
            await context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error cancelling payment");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error cancelling payment: {@dto}", dto);
            return Error.UnknownError;
        }
    }

    public Task<Either<IEnumerable<PaymentDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<PaymentDTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<PaymentDTO>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Payment
                .Include(p => p.Client)
                .Include(p => p.Store)
                .Include(p => p.AccountChartRegister)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var searchTerm = filter.Search?.Trim().ToUpperInvariant();
                if (!string.IsNullOrEmpty(searchTerm)) 
                {
                    query = query.Where(p =>
                        p.Description.ToUpper().Contains(searchTerm) ||
                        p.DocumentNumber.ToUpper().Contains(searchTerm) ||
                        p.ShortId.ToString().ToUpper().Contains(searchTerm) ||
                        p.Id.ToString().ToUpper().Contains(searchTerm)
                    );
                }
            } 
            else 
            {
                query = query.Where(p => 
                    p.Situation != DebtSituation.CANCELADO && 
                    p.Situation != DebtSituation.LIQUIDADO);
            }

            return Left(query.Select(p => p.ModelToDTO()));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable payment.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all payment");
            return Error.UnknownError;
        }
    }

    public Task<Either<IQueryable<PaymentDTO>, Error>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<PaymentDTO, Error>> UpdateAsync(PaymentDTO dto)
    {
        try
        {
            await using var context = await ContextFactory.CreateDbContextAsync();

            var payment = await context.Payment
                .FirstOrDefaultAsync(p => p.Id == dto.Id);

            if (payment == null)
                return new Error(
                    "PaymentService.Update",
                    "Conta a receber não encontrada.");

            if (payment.Situation == DebtSituation.CANCELADO)
            {
                return new Error(
                    "PaymentService.Update",
                    "Contas canceladas não podem ser alteradas.");
            }

            // Verifica duplicidade: DocumentNumber único por Cliente
            var duplicatedDocument = await context.Payment
                .AsNoTracking()
                .AnyAsync(p =>
                    p.Id != dto.Id &&
                    p.ClientId == dto.ClientId &&
                    p.DocumentNumber == dto.Document);

            if (duplicatedDocument)
                return new Error(
                    "PaymentService.Update",
                    "Já existe uma conta a receber para este cliente com este número de documento.");

            payment.ClientId = dto.ClientId;
            payment.StoreId = dto.StoreId;
            payment.IssueDate = dto.IssueDate;
            payment.DueDate = dto.DueDate;
            payment.Amount = dto.Amount;
            payment.DocumentNumber = dto.Document;
            payment.Observation = dto.Observation;
            payment.Description = dto.Description;
            payment.AccountChartRegisterId =
                dto.AccountChartRegisterId == Guid.Empty
                    ? null
                    : dto.AccountChartRegisterId;

            await context.SaveChangesAsync();
            return payment.ModelToDTO();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating payment");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating payment: {@dto}", dto);
            return Error.UnknownError;
        }
    }
}