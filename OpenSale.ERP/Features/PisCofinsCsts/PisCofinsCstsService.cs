using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Domain.Common;
using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Interfaces;
using SmartCtor.Monadics;

namespace OpenSale.ERP.Features.PisCofinsCsts;

public class PisCofinsCstsService(IDbContextFactory<ApiContext> dbContextFactory) : IService<PisCofinsCst, PisCofinsCstDto, PisCofinsCstOptional, string> {
    public Task<Result<PisCofinsCstDto, ErrorDomain>> CreateAsync(PisCofinsCstDto dto, CancellationToken cancellationToken = default) {
        throw new NotImplementedException();
    }

    public Task<Option<ErrorDomain>> DeleteAsync(string id, CancellationToken cancellationToken = default) {
        throw new NotImplementedException();
    }

    public async Task<Result<(IEnumerable<PisCofinsCstDto>, int), ErrorDomain>> GetAllAsync(QueryFilter<PisCofinsCst> filter, CancellationToken cancellationToken = default) {
        using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var entity = db.PisCofinsCsts.AsNoTracking();

        var search = filter.Search?.Trim();

        entity = !string.IsNullOrWhiteSpace(search)
            ? entity.Where(e =>
                e.PisCofinsCstId.Contains(search) || e.Description.Contains(search))
            : entity;

        var sort = filter.SortBy;
        if (sort is not Expression<Func<PisCofinsCst, object>> expression) return new ErrorDomain("PisCofinsCsts.GetAllAsync", sort.UnwrapErr());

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

    public async Task<Result<PisCofinsCstDto, ErrorDomain>> GetByIdAsync(string id, CancellationToken cancellationToken = default) {
        using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var model = await db.PisCofinsCsts
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.PisCofinsCstId == id, cancellationToken);

        if (model is not PisCofinsCst result) return new ErrorDomain("PisCofinsCsts.GetByIdAsync", $"PisCofinsCst of code {id} was not found");

        return result.ToDto();
    }

    public Task<Result<PisCofinsCstDto, ErrorDomain>> UpdateAsync(string id, PisCofinsCstOptional dto, CancellationToken cancellationToken = default) {
        throw new NotImplementedException();
    }
}
