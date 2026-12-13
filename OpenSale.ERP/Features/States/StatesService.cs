
using Microsoft.EntityFrameworkCore;
using OpenSale.Domain.Common;
using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Interfaces;
using SmartCtor.Monadics;

namespace OpenSale.ERP.Features.States;

public class StatesService(IDbContextFactory<ApiContext> dbContextFactory) : IService<State, StateDto, StateOptional, StateId>
{
    private Task<ApiContext> Database (CancellationToken cancellationToken) => dbContextFactory.CreateDbContextAsync(cancellationToken);
    public async Task<Result<StateDto, ErrorDomain>> CreateAsync(StateDto dto, CancellationToken cancellationToken)
    {
        using var db = await Database(cancellationToken);

        var model = dto.ToDomain();
        if (model is not State result) return new ErrorDomain("State.CreateAsync", string.Join("\n", model.UnwrapErr().Select(e => e.ErrorMessage)));

        await db.States.AddAsync(result, cancellationToken);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException e)
        {
            return new ErrorDomain("State.CreateAsync", e.InnerException?.Message ?? e.Message);
        }

        return result.ToDto();
    }

    public async Task<Option<ErrorDomain>> DeleteAsync(StateId id, CancellationToken cancellationToken)
    {
        using var db = await Database(cancellationToken);

        var found = await db.States.FindAsync([id], cancellationToken);
        if (found is not State result) return new ErrorDomain("State.DeleteAsync", $"State of code {id} was not found");

        db.States.Remove(result);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException e)
        {
            return new ErrorDomain("State.DeleteAsync", e.InnerException?.Message ?? e.Message);
        }

        return Option<ErrorDomain>.None;
    }

    public async Task<Result<(IEnumerable<StateDto>, int), ErrorDomain>> GetAllAsync(QueryFilter<State> filter, CancellationToken cancellationToken)
    {
        using var db = await Database(cancellationToken);

        var entity = db.States
            .AsNoTracking();

        var search = filter.Search?.Trim();
        // Compare the whole StateId: EF cannot translate member access (.Key) on a value-converted property.
        StateId? code = int.TryParse(search, out var c) ? new StateId(c) : null;

        entity = !string.IsNullOrWhiteSpace(search)
            ? entity.Where(e =>
                (code != null && e.FederalUnityCode == code) ||
                EF.Functions.ILike(e.UnityName, $"%{search}%") ||
                EF.Functions.ILike(e.UnityShortName, $"%{search}%"))
            : entity;

        var sort = filter.SortBy;
        if (sort is string error) return new ErrorDomain("State.GetAllAsync", error);

        entity = filter.IsDesc
            ? entity.OrderByDescending(sort.Unwrap())
            : entity.OrderBy(sort.Unwrap());

        var total = await entity.CountAsync(cancellationToken);
        return (await entity
            .Skip(filter.Page)
            .Take(filter.PageSize)
            .Select(e => e.ToDto())
            .ToListAsync(cancellationToken: cancellationToken), total);
    }

    public async Task<Result<StateDto, ErrorDomain>> GetByIdAsync(StateId id, CancellationToken cancellationToken)
    {
        using var db = await Database(cancellationToken);

        var model = await db.States.FindAsync([id], cancellationToken);
        if (model is not State result) return new ErrorDomain("State.GetByIdAsync", $"State of code {id} was not found");

        return result.ToDto();
    }

    public Task<Result<StateDto, ErrorDomain>> UpdateAsync(StateId Id, StateOptional dto, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
