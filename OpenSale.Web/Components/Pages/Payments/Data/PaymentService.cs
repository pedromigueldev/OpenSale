using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;
using OpenSale.Web.ViewModel;

namespace OpenSale.Web.Services;

public class PaymentService (
    IDbContextFactory<ApiContext> ContextFactory,
    ILogger<PaymentService> Logger,
    UserManager<User> userManager,
    IHttpContextAccessor httpContextAccessor
) : IService<PaymentDTO>
{
    public async Task<User?> GetCurrentUserAsync()
    {
        var principal = httpContextAccessor.HttpContext?.User;

        if (principal == null)
            return null;

        return await userManager.GetUserAsync(principal);
    }

    public async Task<Either<PaymentDTO, ErrorDomain>> CreateAsync(PaymentDTO dto)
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
                return new ErrorDomain(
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating payment: {@dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(PaymentDTO dto)
    {
        try
        {
            await using var context = await ContextFactory.CreateDbContextAsync();
            var payment = await context.Payment
                .FirstOrDefaultAsync(p => p.Id == dto.Id);

            if (payment == null)
                return new ErrorDomain(
                    "PaymentService.Cancel",
                    "Conta a receber não encontrada.");

            if (payment.Situation == DebtSituation.LIQUIDADO)
                return new ErrorDomain(
                    "PaymentService.Cancel",
                    "Contas liquidadas não podem ser canceladas.");

            if (payment.Situation == DebtSituation.CANCELADO)
                return new ErrorDomain(
                    "PaymentService.Cancel",
                    "Esta conta já está cancelada.");

            payment.Situation = DebtSituation.CANCELADO;
            await context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error cancelling payment");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error cancelling payment: {@dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<IEnumerable<PaymentDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<PaymentDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<PaymentDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all payment");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<IQueryable<PaymentDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<PaymentDTO, ErrorDomain>> UpdateAsync(PaymentDTO dto)
    {
        try
        {
            await using var context = await ContextFactory.CreateDbContextAsync();

            var payment = await context.Payment
                .FirstOrDefaultAsync(p => p.Id == dto.Id);

            if (payment == null)
                return new ErrorDomain(
                    "PaymentService.Update",
                    "Conta a receber não encontrada.");

            if (payment.Situation == DebtSituation.CANCELADO)
            {
                return new ErrorDomain(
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
                return new ErrorDomain(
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating payment: {@dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }
}