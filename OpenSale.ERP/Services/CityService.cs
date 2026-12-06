
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Domain.Common;
using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Interfaces;
using SmartCtor.Monadics;

namespace OpenSale.ERP.Services;

public class CityService(IDbContextFactory<ApiContext> dbContextFactory) : IService<City, CityDto, CityOptional>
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

    public async Task<Result<IEnumerable<CityDto>, ErrorDomain>> GetAllAsync(QueryFilter<City> filter, CancellationToken cancellationToken)
    {
        using var db = await Database(cancellationToken);

        var entity = db.Cities
            .AsNoTracking()
            .AsQueryable()
            .Where(e => new List<string>(){$"{e.CityCode}", $"{e.CityName}", $"{e.FederalUnityCode}"}.Any(e => e == filter.Search));

        entity = filter.IsDesc 
            ? entity.OrderByDescending(filter.SortBy)
            : entity.OrderBy(filter.SortBy);
        
        return entity
            .Select(e => e.ToDto())
            .Skip(filter.Page - 1)
            .Take(filter.PageSize);
    }

    public async Task<Result<CityDto, ErrorDomain>> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        using var db = await Database(cancellationToken);

        var model = await db.Cities.FindAsync([id], cancellationToken);
        if (model is not City result) return new ErrorDomain("City.DeleteAsync", $"City of code {id} was not found");

        return result.ToDto();
    }

    public async Task<Result<IQueryable<City>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter<City> filter, CancellationToken cancellationToken)
    {
        var db = await Database(cancellationToken);

        var entity = db.Cities
            .AsNoTracking()
            .AsQueryable();

        entity = filter.IsDesc 
            ? entity.OrderByDescending(filter.SortBy)
            : entity.OrderBy(filter.SortBy);
        
        return entity
            .Skip(filter.Page)
            .Take(filter.PageSize);
    }

    public async Task<Result<IQueryable<City>, ErrorDomain>> GetQueryableAsync(CancellationToken cancellationToken)
    {
        var db = await Database(cancellationToken);
        return db.Cities
            .AsNoTracking()
            .AsQueryable();
    }

    public Task<Result<CityDto, ErrorDomain>> UpdateAsync(CityOptional dto, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}