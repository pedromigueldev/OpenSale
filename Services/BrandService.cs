
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public static class BrandError
{
    public static readonly ErrorDomain BrandExists = new ErrorDomain(
        "BrandError.SameEntity", "Marca já cadastrada.");

    public static readonly ErrorDomain NotFound = new ErrorDomain(
        "BrandError.NotFound", "Entidade inexistente");
}
public class BrandService(IDbContextFactory<ApiContext> ContextFactory, ILogger<BrandService> Logger) : IService<BrandDTO>
{
    public async Task<Either<BrandDTO, ErrorDomain>> CreateAsync(BrandDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.Brand.AnyAsync(e => e.Description.Trim().ToLower().Equals(dto.Description.Trim().ToLower())))
                return BrandError.BrandExists;

            var entity = Brand.DTOToModel(dto);

            _context.Brand.Add(entity);
            await _context.SaveChangesAsync();

            return dto;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating supplier: {dto}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating supplier: {dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(BrandDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Brand.FindAsync(dto.Id);
            if (entity == null)
                return false;

            _context.Brand.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting Brand {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting Brand {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<BrandDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Brand

                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(s =>
                    s.ShortId.ToString().Contains(filter.Search) ||
                    (s.Description != null && s.Description.Contains(filter.Search))
                );
            }

            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(Brand), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(Brand), property.Type);

                query = (IQueryable<Brand>)method.Invoke(null, [query, selector])!;
            }

            var result = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(s => Brand.ModelToDTO(s))
                .ToListAsync();

            return result;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing brands.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all brands.");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<BrandDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<BrandDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Brand.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    (c.Description != null && c.Description.Trim().ToLower().Contains(filter.Search.Trim().ToLower()))
                );
            }
            return Left(query.Select(c => Brand.ModelToDTO(c)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable brands.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all brands");
            return ErrorDomain.UnknownError;
        }
    }


    public Task<Either<IQueryable<BrandDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<BrandDTO, ErrorDomain>> UpdateAsync(BrandDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Brand.FindAsync(dto.Id);
            if (entity == null)
                return BrandError.NotFound;

            entity.SetFromDTO(dto);
            await _context.SaveChangesAsync();
            return Brand.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating Brand {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating Brand {}", dto);
            return ErrorDomain.UnknownError;
        }
    }
}