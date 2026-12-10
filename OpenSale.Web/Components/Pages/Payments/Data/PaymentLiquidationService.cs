// OpenSale.Web.Services/PaymentLiquidationService.cs
using EFCore.BulkExtensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public class PaymentLiquidationService
(IDbContextFactory<ApiContext> ContextFactory,
 ILogger<PaymentLiquidationService> Logger,
 UserManager<User> userManager,
 IHttpContextAccessor httpContextAccessor) : IPaymentLiquidationService
{

    public async Task<User?> GetCurrentUserAsync()
    {
        var principal = httpContextAccessor.HttpContext?.User;

        if (principal == null)
            return null;

        return await userManager.GetUserAsync(principal);
    }

    public async Task<Either<List<PaymentDTO>, ErrorDomain>> LiquidateAllAsync(
        PaymentFilter filter,
        PaymentLiquidationDTO liquidationDTO)
    {
        try
        {
            var queryableResult = await GetFilteredQueryableAsync(new QueryFilter());

            return await queryableResult.Match<Task<Either<List<PaymentDTO>, ErrorDomain>>>(
                async iQueryable =>
                {
                    if (filter.Client?.Id is Guid customerId && customerId != Guid.Empty)
                        iQueryable = iQueryable.Where(x => x.ClientId == customerId);

                    if (filter.DueDate.HasValue)
                        iQueryable = iQueryable.Where(x => x.DueDate.Date == filter.DueDate.Value.Date);

                    iQueryable = iQueryable.Where(x => x.Situation == filter.Situation.ToDebitSituation());

                    var filteredIds = await iQueryable.Select(p => p.Id).ToListAsync();

                    if (!filteredIds.Any())
                        return new ErrorDomain("PaymentLiquidationService.LiquidateAll",
                            "Nenhuma conta a receber encontrada com os filtros especificados.");

                    var _context = await ContextFactory.CreateDbContextAsync();

                    var account = await _context.CurrentAccounts
                        .FirstOrDefaultAsync(ca => ca.Id == liquidationDTO.CurrentAccountId && ca.IsActive);

                    if (account == null)
                        return new ErrorDomain("PaymentLiquidationService.LiquidateAll",
                            "Conta corrente não encontrada ou inativa.");

                    var payments = await _context.Payment
                        .Include(p => p.Client)
                        .Where(p => filteredIds.Contains(p.Id))
                        .OrderBy(p => p.DueDate)
                        .ToListAsync();

                    var remainingAmount = liquidationDTO.AmountToReceive;
                    var totalReceived = 0m;

                    foreach (var payment in payments)
                    {
                        if (remainingAmount <= 0) break;

                        var receiptForThisPayment = Math.Min(remainingAmount, payment.RemainingBalance);

                        payment.RemainingBalance -= receiptForThisPayment;
                        payment.Situation = payment.RemainingBalance == 0
                            ? DebtSituation.LIQUIDADO
                            : DebtSituation.PARCIALMENTE_LIQUIDADO;

                        remainingAmount -= receiptForThisPayment;
                        totalReceived += receiptForThisPayment;
                    }

                    var user = await GetCurrentUserAsync();
                    var userName = user switch
                    {
                        null => throw new InvalidOperationException("Invalid user"),
                        var a => a.NormalizedUserName
                    };

                    var movement = new CurrentAccountMovement
                    {
                        CurrentAccountId = account.Id,
                        Amount = totalReceived,
                        MovementType = AccountChartDirection.Inflow,
                        PaymentReason = AccountChartFlow.AccountsReceivableSettlement,
                        Date = liquidationDTO.ReceiptDate,
                        Description = $"Recebimento em lote - {payments.Count} contas",
                        CreatedByUser = userName
                    };

                    await _context.CurrentAccountMovements.AddAsync(movement);
                    account.Balance += totalReceived;
                    await _context.SaveChangesAsync();

                    Logger.LogInformation(
                        "Bulk receipt: {Count} payments, Total: {Total}, Account: {AccountId}",
                        payments.Count, totalReceived, account.Id);

                    return payments.Select(p => p.ModelToDTO()).ToList();
                },
                async error => error
            );
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error during bulk receipt of all filtered payments.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error during bulk receipt of all filtered payments.");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<List<PaymentDTO>, ErrorDomain>> LiquidateSelectedAsync(PaymentLiquidationDTO liquidationDTO)
    {
        try
        {
            var selectedIds = liquidationDTO.PaymentIds;

            if (!selectedIds.Any())
                return new ErrorDomain("PaymentLiquidationService.LiquidateSelected",
                    "Nenhuma conta selecionada para recebimento.");

            var _context = await ContextFactory.CreateDbContextAsync();

            var account = await _context.CurrentAccounts
                .FirstOrDefaultAsync(ca => ca.Id == liquidationDTO.CurrentAccountId && ca.IsActive);

            if (account == null)
                return new ErrorDomain("PaymentLiquidationService.LiquidateSelected",
                    "Conta corrente não encontrada ou inativa.");

            var payments = await _context.Payment
                .Include(p => p.Client)
                .Where(p => selectedIds.Contains(p.Id))
                .ToListAsync();

            var orderedPayments = selectedIds
                .Select(id => payments.FirstOrDefault(p => p.Id == id))
                .Where(p => p != null)
                .Cast<Payment>()
                .ToList();

            var invalidPayments = orderedPayments.Where(p =>
                p.Situation == DebtSituation.CANCELADO ||
                p.Situation == DebtSituation.LIQUIDADO).ToList();

            if (invalidPayments.Count != 0)
                return new ErrorDomain("PaymentLiquidationService.LiquidateSelected",
                    $"Contas inválidas: {string.Join(", ", invalidPayments.Select(p => p.DocumentNumber))}");

            var remainingAmount = liquidationDTO.AmountToReceive;
            var totalReceived = 0m;

            foreach (var payment in orderedPayments)
            {
                if (remainingAmount <= 0) break;

                var receiptForThisPayment = Math.Min(remainingAmount, payment.RemainingBalance);

                payment.RemainingBalance -= receiptForThisPayment;
                payment.Situation = payment.RemainingBalance == 0
                    ? DebtSituation.LIQUIDADO
                    : DebtSituation.PARCIALMENTE_LIQUIDADO;

                remainingAmount -= receiptForThisPayment;
                totalReceived += receiptForThisPayment;
            }

            var user = await GetCurrentUserAsync();
            var userName = user switch
            {
                null => throw new InvalidOperationException("Invalid user"),
                var a => a.NormalizedUserName
            };
            var movement = new CurrentAccountMovement
            {
                CurrentAccountId = account.Id,
                Amount = totalReceived,
                MovementType = AccountChartDirection.Inflow,
                PaymentReason = AccountChartFlow.AccountsReceivableSettlement,
                Date = liquidationDTO.ReceiptDate,
                Description = $"Recebimento - {orderedPayments.Count} contas selecionadas",
                CreatedByUser = userName
            };

            await _context.CurrentAccountMovements.AddAsync(movement);
            account.Balance += totalReceived;
            await _context.SaveChangesAsync();

            Logger.LogInformation(
                "Selected receipt: {Count} payments, Total: {Total}, Account: {AccountId}",
                orderedPayments.Count, totalReceived, account.Id);

            return orderedPayments.Select(p => p.ModelToDTO()).ToList();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error during selected payments receipt.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error during selected payments receipt.");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IQueryable<Payment>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Payment
                .Include(p => p.Client)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim();

                query = query.Where(p =>
                    p.DocumentNumber != null && EF.Functions.ILike(p.DocumentNumber, $"%{search}%") ||
                    p.Description != null && EF.Functions.ILike(p.Description, $"%{search}%") ||
                    p.Client!.Name != null && EF.Functions.ILike(p.Client.Name, $"%{search}%")
                );

                if (int.TryParse(search, out var intValue))
                {
                    query = query.Where(p => p.ShortId == intValue);
                }

                if (Guid.TryParse(search, out var guidValue))
                {
                    query = query.Where(p => p.Id == guidValue || p.ClientId == guidValue);
                }
            }

            return Left(query);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable Payment.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all Payment");
            return ErrorDomain.UnknownError;
        }
    }
}