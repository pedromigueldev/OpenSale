using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public static class StoreError
{
    public static readonly ErrorDomain StoreExists = new ErrorDomain(
        "StoreError.SameEntity", "Loja já cadastrada.");
    
    public static readonly ErrorDomain NotFound = new ErrorDomain(
        "StoreError.NotFound", "Loja inexistente");
}

public class StoreService(IDbContextFactory<ApiContext> ContextFactory, ILogger<StoreService> Logger) : IService<StoreDTO>
{
    public async Task<Either<IEnumerable<StoreDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        try
        { 
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.Store.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                entity = entity.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    (c.Document != null && c.Document.Contains(filter.Search)) ||
                    (c.ShortName != null && c.ShortName.Contains(filter.Search)) ||
                    (c.Name != null && c.Name.Contains(filter.Search))
                );
            }
            
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(Store), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(Store), property.Type);

                entity = (IQueryable<Store>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Select(c => Store.ModelToDTO(c))
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing stores.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all stores");
            return ErrorDomain.UnknownError;
        }
    }
    public async Task<Either<IQueryable<StoreDTO>, ErrorDomain>> GetQueryableAsync()
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var res = _context.Store.AsNoTracking().Select(C => Store.ModelToDTO(C)).AsQueryable();
            return Left(res);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable stores.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all stores");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IQueryable<StoreDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Store.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    (c.Document != null && c.Document.Contains(filter.Search)) ||
                    (c.ShortName != null && c.ShortName.Contains(filter.Search)) ||
                    (c.Name != null && c.Name.Contains(filter.Search))
                );
            }
            return Left(query.Select(c => Store.ModelToDTO(c)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable stores.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all stores");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<StoreDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Store.Where(e => e.ShortId == id).FirstOrDefaultAsync();

            if (entity is null)
                return StoreError.NotFound;

            return Store.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Error retrieving store of id {id} due to DB.", id);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving store of id {id}", id);
            return ErrorDomain.UnknownError;
        }
    }
    public async Task<Either<StoreDTO, ErrorDomain>> CreateAsync(StoreDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.Store.AnyAsync(e => e.Document == dto.Document))
                return StoreError.StoreExists;

            var entity = Store.DTOToModel(dto);

            _context.Store.Add(entity);
            await _context.SaveChangesAsync();

            return dto;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating store: {dto}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating store: {dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }
    public async Task<Either<StoreDTO, ErrorDomain>> UpdateAsync(StoreDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Store.FindAsync(dto.Id);
            if (entity == null)
                return StoreError.NotFound;

            entity.SetFromDTO(dto);
            await _context.SaveChangesAsync();
            return Store.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating store {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating store {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(StoreDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Store.FindAsync(dto.Id);
            if (entity == null)
                return false;

            _context.Store.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting store {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting store {}", dto);
            return ErrorDomain.UnknownError;
        }
    }
}   