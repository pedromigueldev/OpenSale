
using Microsoft.EntityFrameworkCore;
using OpenSale.Domain.Common;
using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Interfaces;
using SmartCtor.Monadics;

namespace OpenSale.ERP.Features.Cities;

public class CitiesService(IDbContextFactory<ApiContext> dbContextFactory) : IService<City, CityDto, CityOptional>
{
    private Task<ApiContext> Database (CancellationToken cancellationToken) => dbContextFactory.CreateDbContextAsync(cancellationToken);
    public async Task<Result<CityDto, ErrorDomain>> CreateAsync(CityDto dto, CancellationToken cancellationToken)
    {
        using var db = await Database(cancellationToken);
        
        var model = dto.ToDomain();
        if (model is not City result) return new ErrorDomain("City.CreateAsync", string.Join("\n", model.UnwrapErr().Select(e => e.ErrorMessage)));

        await db.Cities.AddAsync(result, cancellationToken);
        return dto;
    }

    public async Task<Option<ErrorDomain>> DeleteAsync(CityDto dto, CancellationToken cancellationToken)
    {
        using var db = await Database(cancellationToken);

        var found = await db.Cities.FindAsync([dto.CityCode], cancellationToken);
        if (found is not City result) return new ErrorDomain("City.DeleteAsync", $"City of code {dto.CityCode} was not found");

        db.Cities.Remove(result);

        return Option<ErrorDomain>.None;
    }

    public async Task<Result<(IEnumerable<CityDto>, int), ErrorDomain>> GetAllAsync(QueryFilter<City> filter, CancellationToken cancellationToken)
    {
        using var db = await Database(cancellationToken);

        var entity = db.Cities
            .Include(c => c.State)
            .AsNoTracking();
        
        var search = filter.Search?.Trim();
        int? code = int.TryParse(search, out var c) ? c : null;

        entity = !string.IsNullOrWhiteSpace(search)
            ? entity.Where(e =>
                (code.HasValue && (e.CityCode == code.Value || e.FederalUnityCode == code.Value)) ||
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

    public async Task<Result<CityDto, ErrorDomain>> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        using var db = await Database(cancellationToken);

        var model = await db.Cities.FindAsync([id], cancellationToken);
        if (model is not City result) return new ErrorDomain("City.DeleteAsync", $"City of code {id} was not found");

        return result.ToDto();
    }

    public Task<Result<CityDto, ErrorDomain>> UpdateAsync(CityOptional dto, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}