using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Domain.Common;
using OpenSale.Domain.Dto;
using OpenSale.ERP.Interfaces;
using SmartCtor.Monadics;

namespace OpenSale.ERP.Features.IcmsCsts;

public class IcmsCstsService(IDbContextFactory<ApiContext> dbContextFactory) : IService<Domain.Model.IcmsCst, IcmsCstDto, Domain.Model.IcmsCstOptional, string> {
    public async Task<Result<IcmsCstDto, ErrorDomain>> CreateAsync(IcmsCstDto dto, CancellationToken cancellationToken = default) {
        throw new NotImplementedException();
    }

    public Task<Option<ErrorDomain>> DeleteAsync(string id, CancellationToken cancellationToken = default) {
        throw new NotImplementedException();
    }

    public async Task<Result<(IEnumerable<IcmsCstDto>, int), ErrorDomain>> GetAllAsync(QueryFilter<Domain.Model.IcmsCst> filter, CancellationToken cancellationToken = default) {
         using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var entity = db.IcmsCsts
            .AsNoTracking();

        var search = filter.Search?.Trim();

        entity = !string.IsNullOrWhiteSpace(search)
            ? entity.Where(e =>
                EF.Functions.ILike(e.IcmsCstId, $"%{search}%") ||
                EF.Functions.ILike(e.Description, $"%{search}%"))
            : entity;

        var sort = filter.SortBy;
        if (sort is not Expression<Func<Domain.Model.IcmsCst, object>> expression) return new ErrorDomain("IcmsCst.GetAllAsync", sort.UnwrapErr());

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

    public async Task<Result<IcmsCstDto, ErrorDomain>> GetByIdAsync(string id, CancellationToken cancellationToken = default) {
        using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var model = await db.IcmsCsts
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.IcmsCstId == id, cancellationToken);

        if (model is not Domain.Model.IcmsCst result) return new ErrorDomain("IcmsCst.GetByIdAsync", $"IcmsCst of code {id} was not found");

        return result.ToDto();
    }

    public Task<Result<IcmsCstDto, ErrorDomain>> UpdateAsync(string id, Domain.Model.IcmsCstOptional dto, CancellationToken cancellationToken = default) {
        throw new NotImplementedException();
    }
}