
using Microsoft.EntityFrameworkCore;
using OpenSale.Domain.Common;
using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Interfaces;
using SmartCtor.Monadics;

namespace OpenSale.ERP.Features.Cities;

public class CitiesService(IDbContextFactory<ApiContext> dbContextFactory) : IService<City, CityDto, CityOptional, CityId>
{
    private Task<ApiContext> Database (CancellationToken cancellationToken) => dbContextFactory.CreateDbContextAsync(cancellationToken);
    public async Task<Result<CityDto, ErrorDomain>> CreateAsync(CityDto dto, CancellationToken cancellationToken)
    {
        using var db = await Database(cancellationToken);
        
        var model = dto.ToDomain();
        if (model is not City result) return new ErrorDomain("City.CreateAsync", string.Join("\n", model.UnwrapErr().Select(e => e.ErrorMessage)));

        if (result.FederalUnityCode != result.State.FederalUnityCode)
            return new ErrorDomain("City.CreateAsync", $"FederalUnityCode {result.FederalUnityCode} does not match the state's code {result.State.FederalUnityCode}");

        db.States.Attach(result.State);
        await db.Cities.AddAsync(result, cancellationToken);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException e)
        {
            return new ErrorDomain("City.CreateAsync", e.InnerException?.Message ?? e.Message);
        }

        return result.ToDto();
    }

    public async Task<Option<ErrorDomain>> DeleteAsync(CityId id, CancellationToken cancellationToken)
    {
        using var db = await Database(cancellationToken);

        var found = await db.Cities.FindAsync([id], cancellationToken);
        if (found is not City result) return new ErrorDomain("City.DeleteAsync", $"City of code {id} was not found");

        db.Cities.Remove(result);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException e)
        {
            return new ErrorDomain("City.DeleteAsync", e.InnerException?.Message ?? e.Message);
        }

        return Option<ErrorDomain>.None;
    }

    public async Task<Result<(IEnumerable<CityDto>, int), ErrorDomain>> GetAllAsync(QueryFilter<City> filter, CancellationToken cancellationToken)
    {
        using var db = await Database(cancellationToken);

        var entity = db.Cities
            .Include(c => c.State)
            .AsNoTracking();
        
        var search = filter.Search?.Trim();
        // Compare whole strong ids: EF cannot translate member access (.Key) on a value-converted property.
        var isCode = int.TryParse(search, out var c);
        var cityCode = new CityId(c);
        var stateCode = new StateId(c);

        entity = !string.IsNullOrWhiteSpace(search)
            ? entity.Where(e =>
                (isCode && (e.CityCode == cityCode || e.FederalUnityCode == stateCode)) ||
                EF.Functions.ILike(e.CityName, $"%{search}%") ||
                EF.Functions.ILike(e.State.UnityShortName, $"%{search}%"))
            : entity;

        var sort = filter.SortBy;
        if (sort is string error) return new ErrorDomain("City.GetAllAsync", error);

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

    public async Task<Result<CityDto, ErrorDomain>> GetByIdAsync(CityId id, CancellationToken cancellationToken)
    {
        using var db = await Database(cancellationToken);

        var model = await db.Cities
            .Include(c => c.State)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CityCode == id, cancellationToken);
        if (model is not City result) return new ErrorDomain("City.GetByIdAsync", $"City of code {id} was not found");

        return result.ToDto();
    }

    public Task<Result<CityDto, ErrorDomain>> UpdateAsync(CityId Id, CityOptional dto, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}