
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Domain.Common;
using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Interfaces;
using SmartCtor.Monadics;
using ImmutableDomain.EntityFrameworkCore.Implementation;

namespace OpenSale.ERP.Features.Cfops;

public class CfopsService(IDbContextFactory<ApiContext> dbContextFactory) : IService<Cfop, CfopDto, CfopOptional, string> {
    public async Task<Result<CfopDto, ErrorDomain>> CreateAsync(CfopDto dto, CancellationToken cancellationToken = default) {
        throw new NotImplementedException();
    }

    public async Task<Option<ErrorDomain>> DeleteAsync(string id, CancellationToken cancellationToken = default) {
        throw new NotImplementedException();
    }

    public async Task<Result<(IEnumerable<CfopDto>, int), ErrorDomain>> GetAllAsync(QueryFilter<Cfop> filter, CancellationToken cancellationToken = default) {
        using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var entity = db.Cfops.AsNoTracking();

        var search = filter.Search?.Trim();

        entity = !string.IsNullOrWhiteSpace(search)
            ? entity.Where(e =>
                e.Id.Contains(search) || e.Description.Contains(search))
            : entity;

        var sort = filter.SortBy;
        if (sort is not Expression<Func<Cfop, object>> expression) return new ErrorDomain("Cfops.GetAllAsync", sort.UnwrapErr());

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

    public async Task<Result<CfopDto, ErrorDomain>> GetByIdAsync(string id, CancellationToken cancellationToken = default) {
        using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var model = await db.Cfops
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (model is not Cfop result) return new ErrorDomain("Cfops.GetByIdAsync", $"Cfop of code {id} was not found");

        return result.ToDto();
    }

    public async Task<Result<CfopDto, ErrorDomain>> UpdateAsync(string Id, CfopOptional dto, CancellationToken cancellationToken = default) {
        using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var theory = await db.Cfops.FindAsync([Id], cancellationToken);
        if (theory is null) return new ErrorDomain("Cfops.Update", $"Entity of code {Id} was not found");

        var patched = theory.CreatePathced(dto);
        if (patched is not Cfop edited) return new ErrorDomain("Cfop.Update", string.Join(", ", patched.UnwrapErr().Select(e => e.ErrorMessage)));

        db.UpdateImmutable(edited);
        try 
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException e)
        {
            return new ErrorDomain("Cfop.Update", e.InnerException?.Message ?? e.Message);
        }

        return edited.ToDto();
    }
}