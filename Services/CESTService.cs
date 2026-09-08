
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Components.Pages.NCM.Data;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public static class CESTError
{
    public static readonly ErrorDomain CESTExists = new ErrorDomain(
        "CESTError.SameEntity", "CEST já cadastrada.");

    public static readonly ErrorDomain NotFound = new ErrorDomain(
        "CESTError.NotFound", "Entidade inexistente");
}

public class CESTService(IDbContextFactory<ApiContext> ContextFactory, ILogger<BrandService> Logger) : IService<CESTDTO>
{
    public async Task<Either<CESTDTO, ErrorDomain>> CreateAsync(CESTDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.CEST.AnyAsync(e => e.Description.Trim().ToLower().Equals(dto.Description.Trim().ToLower())))
                return CESTError.CESTExists;

            var entity = CEST.DTOToModel(dto);

            foreach (var ncmDto in dto.NCMs)
            {
                var existingNcm = await _context.NCM
                    .FirstOrDefaultAsync(n => n.NCMId == ncmDto.NCMId);
                
                if (existingNcm != null)
                {
                    entity.NCMs.Add(existingNcm);
                }
            }

            _context.CEST.Add(entity);
            await _context.SaveChangesAsync();
            return dto;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating CEST: {dto}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating CEST: {dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(CESTDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.CEST.FindAsync(dto.Id);
            if (entity == null)
                return false;

            _context.CEST.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting CEST {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting CEST {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<CESTDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        try
        { 
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.CEST.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                entity = entity.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    c.CestId.ToString().Contains(filter.Search) ||
                    (c.Description != null && c.Description.Contains(filter.Search))
                );
            }
            
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(CEST), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(CEST), property.Type);

                entity = (IQueryable<CEST>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Select(c => CEST.ModelToDTO(c))
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing CEST.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all CEST");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<CESTDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<CESTDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.CEST.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    (c.Description != null && c.Description.Trim().ToLower().Contains(filter.Search.Trim().ToLower()))
                );
            }
            return Left(query.Include(e => e.NCMs).Select(c => CEST.ModelToDTO(c)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable CESTs.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all CESTs");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<IQueryable<CESTDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<CESTDTO, ErrorDomain>> UpdateAsync(CESTDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.CEST.Include(e => e.NCMs).Where( e => e.Id == dto.Id).FirstAsync();
            if (entity == null)
                return CESTError.NotFound;
            if (entity.CestId != dto.CestId && await _context.CEST.AnyAsync(e => e.CestId == dto.CestId))
                return CESTError.CESTExists;

            entity.SetFromDTO(dto); 

            var toRemove = entity.NCMs
                .Where(e => !dto.NCMs.Any(d => d.Id == e.Id))
                .ToList();

            foreach (var ncm in toRemove)
                entity.NCMs.Remove(ncm);

            foreach (var child in dto.NCMs)
            {
                if (!entity.NCMs.Any(e => e.Id == child.Id))
                {
                    var ncm = await _context.NCM.FindAsync(child.Id)
                            ?? NCM.DTOToModel(child);

                    entity.NCMs.Add(ncm);
                }
            }

            await _context.SaveChangesAsync();
            return CEST.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating CEST {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating CEST {}", dto);
            return ErrorDomain.UnknownError;
        }
    }
}