
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Domain.Common;
using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Interfaces;
using SmartCtor.Monadics;
using ImmutableDomain.EntityFrameworkCore.Implementation;

namespace OpenSale.ERP.Features.Banks;

public class BanksService(IDbContextFactory<ApiContext> dbContextFactory) : IService<Bank, BankDto, BankOptional, string> {
    public async Task<Result<BankDto, ErrorDomain>> CreateAsync(BankDto dto, CancellationToken cancellationToken = default) {
        using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var model = dto.ToDomain();
        if (model is not Bank result) 
            return new ErrorDomain("Bank.CreateAsync", string.Join("\n", model.UnwrapErr().Select(e => e.ErrorMessage)));

        if (db.Banks.Any(e => e.Code == result.Code))
            return new ErrorDomain("Bank.CreateAsync", $"Bank of code {result.Code} already exists...");

        await db.Banks.AddAsync(result, cancellationToken);
        try
        {
            await db.SaveChangesAsync(cancellationToken);   
        }
        catch (DbUpdateException e)
        {
            return new ErrorDomain("Bank.CreateAsync", e.InnerException?.Message ?? e.Message);
        }

        return result.ToDto();
    }

    public async Task<Option<ErrorDomain>> DeleteAsync(string id, CancellationToken cancellationToken = default) {
        using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var test = await db.Banks.FindAsync([id], cancellationToken);

        if (test is not Bank found) return new ErrorDomain("Banks.Delete", $"Bank of code {id} was not found");

        db.Banks.Remove(found);
        try 
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException e)
        {
            return new ErrorDomain("Bank.DeleteAsync", e.InnerException?.Message ?? e.Message);
        }

        return Option<ErrorDomain>.None;
    }

    public async Task<Result<(IEnumerable<BankDto>, int), ErrorDomain>> GetAllAsync(QueryFilter<Bank> filter, CancellationToken cancellationToken = default) {
        using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var entity = db.Banks
            .Include(e => e.CurrentAccounts)
            .AsNoTracking();

        var search = filter.Search?.Trim();

        entity = !string.IsNullOrWhiteSpace(search)
            ? entity.Where(e =>
                EF.Functions.ILike(e.Code, $"%{search}%") ||
                EF.Functions.ILike(e.Name, $"%{search}%"))
            : entity;

        var sort = filter.SortBy;
        if (sort is not Expression<Func<Bank, object>> expression) return new ErrorDomain("Banks.GetAllAsync", sort.UnwrapErr());

        entity = filter.IsDesc
            ? entity.OrderByDescending(expression)
            : entity.OrderBy(expression);

        var total = await entity.CountAsync(cancellationToken);
        return (await entity
            .Skip(filter.Page)
            .Take(filter.PageSize)
            .Select(e => e.ToDto())
            .ToListAsync(cancellationToken: cancellationToken), total);
    }

    public async Task<Result<BankDto, ErrorDomain>> GetByIdAsync(string id, CancellationToken cancellationToken = default) {
        using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var model = await db.Banks
            .Include(c => c.CurrentAccounts)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Code == id, cancellationToken);

        if (model is not Bank result) return new ErrorDomain("Bank.GetByIdAsync", $"Bank of code {id} was not found");

        return result.ToDto();
    }

    public async Task<Result<BankDto, ErrorDomain>> UpdateAsync(string Id, BankOptional dto, CancellationToken cancellationToken = default) {
        using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var theory = await db.Banks.Include(e => e.CurrentAccounts).Where(e => e.Code == Id).FirstOrDefaultAsync(cancellationToken);
        if (theory is null) return new ErrorDomain("Bank.Update", $"Entity of code {Id} was not found");

        var patched = theory.CreatePathced(dto);
        if (patched is not Bank edited) return new ErrorDomain("Bank.Update", string.Join(", ", patched.UnwrapErr().Select(e => e.ErrorMessage)));

        db.UpdateImmutable(edited);
        try 
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException e)
        {
            return new ErrorDomain("Bank.Update", e.InnerException?.Message ?? e.Message);
        }

        return edited.ToDto();
    }
}