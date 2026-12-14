using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Domain.Common;
using OpenSale.Domain.Dto;
using OpenSale.ERP.Interfaces;
using SmartCtor.Monadics;

namespace OpenSale.ERP.Features.TableA;

public class TableAService(IDbContextFactory<ApiContext> dbContextFactory) : IService<Domain.Model.TableA, TableADto, Domain.Model.TableAOptional, string> {
    public async Task<Result<TableADto, ErrorDomain>> CreateAsync(TableADto dto, CancellationToken cancellationToken = default) {
        throw new NotImplementedException();
    }

    public Task<Option<ErrorDomain>> DeleteAsync(string id, CancellationToken cancellationToken = default) {
        throw new NotImplementedException();
    }

    public async Task<Result<(IEnumerable<TableADto>, int), ErrorDomain>> GetAllAsync(QueryFilter<Domain.Model.TableA> filter, CancellationToken cancellationToken = default) {
         using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var entity = db.TableAs
            .AsNoTracking();

        var search = filter.Search?.Trim();

        entity = !string.IsNullOrWhiteSpace(search)
            ? entity.Where(e =>
                EF.Functions.ILike(e.TableAId, $"%{search}%") ||
                EF.Functions.ILike(e.Description, $"%{search}%"))
            : entity;

        var sort = filter.SortBy;
        if (sort is not Expression<Func<Domain.Model.TableA, object>> expression) return new ErrorDomain("TableA.GetAllAsync", sort.UnwrapErr());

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

    public async Task<Result<TableADto, ErrorDomain>> GetByIdAsync(string id, CancellationToken cancellationToken = default) {
        using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var model = await db.TableAs
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.TableAId == id, cancellationToken);

        if (model is not Domain.Model.TableA result) return new ErrorDomain("TableA.GetByIdAsync", $"TableA of code {id} was not found");

        return result.ToDto();
    }

    public Task<Result<TableADto, ErrorDomain>> UpdateAsync(string id, Domain.Model.TableAOptional dto, CancellationToken cancellationToken = default) {
        throw new NotImplementedException();
    }
}