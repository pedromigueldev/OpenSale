using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Domain.Common;
using OpenSale.Domain.Dto;
using OpenSale.ERP.Interfaces;
using SmartCtor.Monadics;

namespace OpenSale.ERP.Features.TableB;

public class TableBService(IDbContextFactory<ApiContext> dbContextFactory) : IService<Domain.Model.TableB, TableBDto, Domain.Model.TableBOptional, string> {
    public async Task<Result<TableBDto, ErrorDomain>> CreateAsync(TableBDto dto, CancellationToken cancellationToken = default) {
        throw new NotImplementedException();
    }

    public Task<Option<ErrorDomain>> DeleteAsync(string id, CancellationToken cancellationToken = default) {
        throw new NotImplementedException();
    }

    public async Task<Result<(IEnumerable<TableBDto>, int), ErrorDomain>> GetAllAsync(QueryFilter<Domain.Model.TableB> filter, CancellationToken cancellationToken = default) {
         using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var entity = db.TableBs
            .AsNoTracking();

        var search = filter.Search?.Trim();

        entity = !string.IsNullOrWhiteSpace(search)
            ? entity.Where(e =>
                EF.Functions.ILike(e.TableBId, $"%{search}%") ||
                EF.Functions.ILike(e.Description, $"%{search}%"))
            : entity;

        var sort = filter.SortBy;
        if (sort is not Expression<Func<Domain.Model.TableB, object>> expression) return new ErrorDomain("TableB.GetAllAsync", sort.UnwrapErr());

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

    public async Task<Result<TableBDto, ErrorDomain>> GetByIdAsync(string id, CancellationToken cancellationToken = default) {
        using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var model = await db.TableBs
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.TableBId == id, cancellationToken);

        if (model is not Domain.Model.TableB result) return new ErrorDomain("TableB.GetByIdAsync", $"TableB of code {id} was not found");

        return result.ToDto();
    }

    public Task<Result<TableBDto, ErrorDomain>> UpdateAsync(string id, Domain.Model.TableBOptional dto, CancellationToken cancellationToken = default) {
        throw new NotImplementedException();
    }
}