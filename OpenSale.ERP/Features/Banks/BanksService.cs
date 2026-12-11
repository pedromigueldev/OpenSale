
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Domain.Common;
using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Interfaces;
using SmartCtor.Monadics;

namespace OpenSale.ERP.Features.Banks;

public class BanksService(IDbContextFactory<ApiContext> dbContextFactory) : IService<Bank, BankDto, BankOptional, string> {
    public Task<Result<BankDto, ErrorDomain>> CreateAsync(BankDto dto, CancellationToken cancellationToken = default) {
        throw new NotImplementedException();
    }

    public Task<Option<ErrorDomain>> DeleteAsync(string id, CancellationToken cancellationToken = default) {
        throw new NotImplementedException();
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

    public Task<Result<BankDto, ErrorDomain>> UpdateAsync(BankOptional dto, CancellationToken cancellationToken = default) {
        throw new NotImplementedException();
    }
}