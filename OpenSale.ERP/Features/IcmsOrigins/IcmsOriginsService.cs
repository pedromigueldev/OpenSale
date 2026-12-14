using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Domain.Common;
using OpenSale.Domain.Dto;
using OpenSale.ERP.Interfaces;
using SmartCtor.Monadics;

namespace OpenSale.ERP.Features.IcmsOrigins;

public class IcmsOriginsService(IDbContextFactory<ApiContext> dbContextFactory) : IService<Domain.Model.IcmsOrigin, IcmsOriginDto, Domain.Model.IcmsOriginOptional, string> {
    public async Task<Result<IcmsOriginDto, ErrorDomain>> CreateAsync(IcmsOriginDto dto, CancellationToken cancellationToken = default) {
        throw new NotImplementedException();
    }

    public Task<Option<ErrorDomain>> DeleteAsync(string id, CancellationToken cancellationToken = default) {
        throw new NotImplementedException();
    }

    public async Task<Result<(IEnumerable<IcmsOriginDto>, int), ErrorDomain>> GetAllAsync(QueryFilter<Domain.Model.IcmsOrigin> filter, CancellationToken cancellationToken = default) {
         using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var entity = db.IcmsOrigins
            .AsNoTracking();

        var search = filter.Search?.Trim();

        entity = !string.IsNullOrWhiteSpace(search)
            ? entity.Where(e =>
                EF.Functions.ILike(e.IcmsOriginId, $"%{search}%") ||
                EF.Functions.ILike(e.Description, $"%{search}%"))
            : entity;

        var sort = filter.SortBy;
        if (sort is not Expression<Func<Domain.Model.IcmsOrigin, object>> expression) return new ErrorDomain("IcmsOrigin.GetAllAsync", sort.UnwrapErr());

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

    public async Task<Result<IcmsOriginDto, ErrorDomain>> GetByIdAsync(string id, CancellationToken cancellationToken = default) {
        using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var model = await db.IcmsOrigins
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.IcmsOriginId == id, cancellationToken);

        if (model is not Domain.Model.IcmsOrigin result) return new ErrorDomain("IcmsOrigin.GetByIdAsync", $"IcmsOrigin of code {id} was not found");

        return result.ToDto();
    }

    public Task<Result<IcmsOriginDto, ErrorDomain>> UpdateAsync(string id, Domain.Model.IcmsOriginOptional dto, CancellationToken cancellationToken = default) {
        throw new NotImplementedException();
    }
}