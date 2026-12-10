// OpenSale.Web.Services/DebtLiquidationService.cs
using EFCore.BulkExtensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public class DebtLiquidationService
(IDbContextFactory<ApiContext> ContextFactory,
 ILogger<DebtLiquidationService> Logger,
 UserManager<User> userManager,
 IHttpContextAccessor httpContextAccessor) : IDebtLiquidationService
{

    public async Task<User?> GetCurrentUserAsync()
    {
        var principal = httpContextAccessor.HttpContext?.User;

        if (principal == null)
            return null;

        return await userManager.GetUserAsync(principal);
    }

    public async Task<Either<List<DebtDTO>, ErrorDomain>> LiquidateAllAsync(
        DebtFilter filter,
        DebtLiquidationDTO liquidationDTO)
    {
        try
        {
            var queryableResult = await GetFilteredQueryableAsync(new QueryFilter());

            return await queryableResult.Match<Task<Either<List<DebtDTO>, ErrorDomain>>>(
                async iQueryable =>
                {
                    if (filter.Supplier?.Id is Guid supplierId && supplierId != Guid.Empty)
                        iQueryable = iQueryable.Where(x => x.SupplierId == supplierId);

                    if (filter.DueDate.HasValue)
                        iQueryable = iQueryable.Where(x => x.DueDate.Date == filter.DueDate.Value.Date);

                    iQueryable = iQueryable.Where(x => x.Situation == filter.Situation.ToDebitSituation());

                    var filteredIds = await iQueryable.Select(d => d.Id).ToListAsync();

                    if (!filteredIds.Any())
                        return new ErrorDomain("DebtLiquidationService.LiquidateAll",
                            "Nenhuma conta a pagar encontrada com os filtros especificados.");

                    var _context = await ContextFactory.CreateDbContextAsync();

                    var account = await _context.CurrentAccounts
                        .FirstOrDefaultAsync(ca => ca.Id == liquidationDTO.CurrentAccountId && ca.IsActive);

                    if (account == null)
                        return new ErrorDomain("DebtLiquidationService.LiquidateAll",
                            "Conta corrente não encontrada ou inativa.");

                    var debts = await _context.Debt
                        .Include(d => d.Supplier)
                        .Where(d => filteredIds.Contains(d.Id))
                        .OrderBy(d => d.DueDate)
                        .ToListAsync();

                    var remainingAmount = liquidationDTO.AmountToPay;
                    var totalPaid = 0m;

                    foreach (var debt in debts)
                    {
                        if (remainingAmount <= 0) break;

                        var paymentForThisDebt = Math.Min(remainingAmount, debt.RemainingBalance);

                        debt.RemainingBalance -= paymentForThisDebt;
                        debt.Situation = debt.RemainingBalance == 0
                            ? DebtSituation.LIQUIDADO
                            : DebtSituation.PARCIALMENTE_LIQUIDADO;

                        remainingAmount -= paymentForThisDebt;
                        totalPaid += paymentForThisDebt;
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
                        Amount = totalPaid,
                        MovementType = AccountChartDirection.Outflow,
                        PaymentReason = AccountChartFlow.AccountsPayableSettlement,
                        Date = liquidationDTO.PaymentDate,
                        Description = $"Liquidação em lote - {debts.Count} contas",
                        CreatedByUser = userName
                    };

                    await _context.CurrentAccountMovements.AddAsync(movement);
                    account.Balance -= totalPaid;
                    await _context.SaveChangesAsync();

                    Logger.LogInformation(
                        "Bulk liquidation: {Count} debts, Total: {Total}, Account: {AccountId}",
                        debts.Count, totalPaid, account.Id);

                    return debts.Select(e => e.ModelToDTO()).ToList();
                },
                async error => error
            );
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error during bulk liquidation of all filtered debts.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error during bulk liquidation of all filtered debts.");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<List<DebtDTO>, ErrorDomain>> LiquidateSelectedAsync(DebtLiquidationDTO liquidationDTO)
    {
        try
        {
            var selectedIds = liquidationDTO.DebtIds;

            if (!selectedIds.Any())
                return new ErrorDomain("DebtLiquidationService.LiquidateSelected",
                    "Nenhuma conta selecionada para liquidação.");

            var _context = await ContextFactory.CreateDbContextAsync();

            var account = await _context.CurrentAccounts
                .FirstOrDefaultAsync(ca => ca.Id == liquidationDTO.CurrentAccountId && ca.IsActive);

            if (account == null)
                return new ErrorDomain("DebtLiquidationService.LiquidateSelected",
                    "Conta corrente não encontrada ou inativa.");

            var debts = await _context.Debt
                .Include(d => d.Supplier)
                .Where(d => selectedIds.Contains(d.Id))
                .ToListAsync();

            var orderedDebts = selectedIds
                .Select(id => debts.FirstOrDefault(d => d.Id == id))
                .Where(d => d != null)
                .Cast<Debt>()
                .ToList();

            var invalidDebts = orderedDebts.Where(d =>
                d.Situation == DebtSituation.CANCELADO ||
                d.Situation == DebtSituation.LIQUIDADO).ToList();

            if (invalidDebts.Count != 0)
                return new ErrorDomain("DebtLiquidationService.LiquidateSelected",
                    $"Contas inválidas: {string.Join(", ", invalidDebts.Select(d => d.DocumentNumber))}");

            var remainingAmount = liquidationDTO.AmountToPay;
            var totalPaid = 0m;

            foreach (var debt in orderedDebts)
            {
                if (remainingAmount <= 0) break;

                var paymentForThisDebt = Math.Min(remainingAmount, debt.RemainingBalance);

                debt.RemainingBalance -= paymentForThisDebt;
                debt.Situation = debt.RemainingBalance == 0
                    ? DebtSituation.LIQUIDADO
                    : DebtSituation.PARCIALMENTE_LIQUIDADO;

                remainingAmount -= paymentForThisDebt;
                totalPaid += paymentForThisDebt;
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
                Amount = totalPaid,
                MovementType = AccountChartDirection.Outflow,
                PaymentReason = AccountChartFlow.AccountsPayableSettlement,
                Date = liquidationDTO.PaymentDate,
                Description = $"Liquidação - {orderedDebts.Count} contas selecionadas",
                CreatedByUser = userName
            };

            await _context.CurrentAccountMovements.AddAsync(movement);
            account.Balance -= totalPaid;
            await _context.SaveChangesAsync();

            Logger.LogInformation(
                "Selected liquidation: {Count} debts, Total: {Total}, Account: {AccountId}",
                orderedDebts.Count, totalPaid, account.Id);

            return orderedDebts.Select(e => e.ModelToDTO()).ToList();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error during selected debts liquidation.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error during selected debts liquidation.");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IQueryable<Debt>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Debt
                .Include(d => d.Supplier)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim();

                query = query.Where(d =>
                    d.DocumentNumber != null && EF.Functions.ILike(d.DocumentNumber, $"%{search}%") ||
                    d.Description != null && EF.Functions.ILike(d.Description, $"%{search}%") ||
                    d.Supplier!.Name != null && EF.Functions.ILike(d.Supplier.Name, $"%{search}%")
                );

                if (int.TryParse(search, out var intValue))
                {
                    query = query.Where(d => d.ShortId == intValue);
                }

                if (Guid.TryParse(search, out var guidValue))
                {
                    query = query.Where(d => d.Id == guidValue || d.SupplierId == guidValue);
                }
            }

            return Left(query);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable Debt.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all Debt");
            return ErrorDomain.UnknownError;
        }
    }
}