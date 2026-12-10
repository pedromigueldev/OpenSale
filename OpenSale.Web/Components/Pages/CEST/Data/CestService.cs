using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.Components.Pages.CEST.Data;

public class CestService(IDbContextFactory<ApiContext> contextFactory, ILogger<BrandService> logger) : IService<CestDto>
{
    public async Task<Either<CestDto, ErrorDomain>> CreateAsync(CestDto dto)
    {
        try
        {
            await using var context = await contextFactory.CreateDbContextAsync();

            if (await context.Cest.AnyAsync(e => e.Description.Trim().ToLower().Equals(dto.Description.Trim().ToLower())))
                return ErrorDomain.Exists;

            var entity = Cest.DTOToModel(dto);

            foreach (var ncmDto in dto.NCMs)
            {
                var existingNcm = await context.NCM
                    .FirstOrDefaultAsync(n => n.NCMId == ncmDto.NCMId);
                
                if (existingNcm != null)
                {
                    entity.NCMs.Add(existingNcm);
                }
            }

            context.Cest.Add(entity);
            await context.SaveChangesAsync();
            return dto;
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database error creating CEST: {dto}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating CEST: {dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(CestDto dto)
    {
        try
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            var entity = await context.Cest.FindAsync(dto.Id);
            if (entity == null)
                return false;

            context.Cest.Remove(entity);
            await context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database error deleting CEST {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting CEST {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<CestDto>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        try
        { 
            await using var context = await contextFactory.CreateDbContextAsync();
            var entity = context.Cest.AsNoTracking().AsQueryable();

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
                var param = Expression.Parameter(typeof(Cest), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(Cest), property.Type);

                entity = (IQueryable<Cest>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Select(c => Cest.ModelToDTO(c))
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database error listing CEST.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving all CEST");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<CestDto, ErrorDomain>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<CestDto>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var context = await contextFactory.CreateDbContextAsync();
            var query = context.Cest.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    c.Description.Trim().ToLower().Contains(filter.Search.Trim().ToLower())
                );
            }
            return Left(query.Include(e => e.NCMs).Select(c => Cest.ModelToDTO(c)));
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database error returning queryable CESTs.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving all CESTs");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<IQueryable<CestDto>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<CestDto, ErrorDomain>> UpdateAsync(CestDto dto)
    {
        try
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            var entity = await context.Cest.Include(e => e.NCMs).Where( e => e.Id == dto.Id).FirstOrDefaultAsync();
            if (entity == null)
                return ErrorDomain.NotFound;
            if (entity.CestId != dto.CestId && await context.Cest.AnyAsync(e => e.CestId == dto.CestId))
                return ErrorDomain.Exists;

            entity.SetFromDTO(dto); 

            var toRemove = entity.NCMs
                .Where(e => dto.NCMs.All(d => d.Id != e.Id))
                .ToList();

            foreach (var ncm in toRemove)
                entity.NCMs.Remove(ncm);

            foreach (var child in dto.NCMs.Where(child => entity.NCMs.All(e => e.Id != child.Id)))
            {
                var ncm = await context.NCM.FindAsync(child.Id)
                          ?? NCM.Data.NCM.DTOToModel(child);

                entity.NCMs.Add(ncm);
            }

            await context.SaveChangesAsync();
            return Cest.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database error updating CEST {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating CEST {}", dto);
            return ErrorDomain.UnknownError;
        }
    }
}