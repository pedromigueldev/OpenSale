using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public static class StoreError
{
    public static readonly Error DocumentExists = new Error(
        "StoreError.SameUser", "Documento já cadastrado.");
    
    public static readonly Error NotFound = new Error(
        "StoreError.NotFound", "Fornecedor inexistente");
}

public class StoreService(IDbContextFactory<ApiContext> ContextFactory, ILogger<StoreService> Logger) : IService<StoreDTO>
{
    public async Task<Either<IEnumerable<StoreDTO>, Error>> GetAllAsync(QueryFilter filter)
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
                .Select(c => Store.ToDTO(c))
                .Skip(filter.Page)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing stores.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all stores");
            return Error.UnknownError;
        }
    }
    public async Task<Either<IQueryable<StoreDTO>, Error>> GetQuerableAsync()
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var res = _context.Store.AsNoTracking().Select(C => Store.ToDTO(C)).AsQueryable();
            return Left(res);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable stores.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all stores");
            return Error.UnknownError;
        }
    }

    public async Task<Either<IQueryable<StoreDTO>, Error>> GetFilteredQuerableAsync(QueryFilter filter)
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
            return Left(query.Select(c => Store.ToDTO(c)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable stores.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all stores");
            return Error.UnknownError;
        }
    }

    public async Task<Either<StoreDTO, Error>> GetByIdAsync(int id)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Store.Where(e => e.ShortId == id).FirstOrDefaultAsync();

            if (entity is null)
                return StoreError.NotFound;

            return Store.ToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Error retrieving store of id {id} due to DB.", id);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving store of id {id}", id);
            return Error.UnknownError;
        }
    }
    public async Task<Either<StoreDTO, Error>> CreateAsync(StoreDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.Store.AnyAsync(e => e.Document == dto.Document))
                return StoreError.DocumentExists;

            var entity = Store.ToModel(dto);

            _context.Store.Add(entity);
            await _context.SaveChangesAsync();

            return dto;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating store: {dto}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating store: {dto}", dto);
            return Error.UnknownError;
        }
    }
    public async Task<Either<StoreDTO, Error>> UpdateAsync(object id, StoreDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Store.FindAsync(id);
            if (entity == null)
                return StoreError.NotFound;

            entity.FromDTO(dto);
            await _context.SaveChangesAsync();
            return Store.ToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating store with ID {}", id);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating store with ID {}", id);
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> DeleteAsync(int id)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Store.Where(e => e.ShortId == id).FirstOrDefaultAsync();
            if (entity == null)
                return StoreError.NotFound;

            _context.Store.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting store with ID {}", id);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting store with ID {}", id);
            return Error.UnknownError;
        }
    }
}   