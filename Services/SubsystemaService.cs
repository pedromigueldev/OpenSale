using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public class SubsystemService(IDbContextFactory<ApiContext> ContextFactory, ILogger<SubsystemService> Logger) : IService<SubsystemDTO>
{
    public static class SubsystemError
    {
        public static readonly Error NotFound = new Error(
            "SubsystemError.NotFound", "Subsystem not found.");
        
        public static readonly Error AlreadyExists = new Error(
            "SubsystemError.AlreadyExists", "A subsystem with this name already exists in this store.");
        
        public static readonly Error PosNumberAlreadyExists = new Error(
            "SubsystemError.PosNumberAlreadyExists", "A subsystem with this POS number already exists in this store.");
        
        public static readonly Error InvalidAPIKey = new Error(
            "SubsystemError.InvalidAPIKey", "Invalid or inactive API Key.");
        
        public static readonly Error APIKeyAlreadyExists = new Error(
            "SubsystemError.APIKeyAlreadyExists", "This API Key is already in use by another subsystem.");
        
        public static readonly Error StoreNotFound = new Error(
            "SubsystemError.StoreNotFound", "The specified store was not found.");
        
        public static readonly Error CannotDeleteActiveSubsystem = new Error(
            "SubsystemError.CannotDeleteActiveSubsystem", "Cannot delete an active subsystem. Deactivate it first.");
    }

    public async Task<Either<IEnumerable<SubsystemDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Subsystems
                .Include(s => s.Store)
                .AsNoTracking()
                .AsQueryable();

            // Search functionality
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(s =>
                    s.ShortId.ToString().Contains(filter.Search) ||
                    (s.Description != null && s.Description.Contains(filter.Search)) ||
                    (s.MachineName != null && s.MachineName.Contains(filter.Search)) ||
                    s.Version!.Contains(filter.Search)
                );
            }

            // Dynamic sorting
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(Subsystem), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(Subsystem), property.Type);

                query = (IQueryable<Subsystem>)method.Invoke(null, [query, selector])!;
            }

            // Foreign key filtering
            query = filter.HasFK switch
            {
                Filter<StoreDTO>(var storeId) => query.Include(e => e.Store).Where(s => s.Store!.Id == storeId),
                _ => query
            };

            var result = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(s => SubsystemMapper.ModelToDTO(s))
                .ToListAsync();

            return result;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing subsystems.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all subsystems.");
            return Error.UnknownError;
        }
    }

    public async Task<Either<IQueryable<SubsystemDTO>, Error>> GetQueryableAsync()
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Subsystems
                .Include(s => s.Store)
                .AsNoTracking()
                .Select(s => SubsystemMapper.ModelToDTO(s))
                .AsQueryable();

            return Left(query);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable subsystems.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving queryable subsystems.");
            return Error.UnknownError;
        }
    }

    public async Task<Either<IQueryable<SubsystemDTO>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Subsystems
                .Include(s => s.Store)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(s =>
                    s.ShortId.ToString().Contains(filter.Search) ||
                    (s.Description != null && s.Description.Contains(filter.Search)) ||
                    (s.MachineName != null && s.MachineName.Contains(filter.Search)) ||
                    s.Version!.Contains(filter.Search)
                );
            }

            return Left(query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(s => SubsystemMapper.ModelToDTO(s)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning filtered queryable subsystems.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving filtered queryable subsystems.");
            return Error.UnknownError;
        }
    }

    public async Task<Either<SubsystemDTO, Error>> GetByIdAsync(int id)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Subsystems
                .Include(s => s.Store)
                .Where(s => s.ShortId == id)
                .FirstOrDefaultAsync();

            if (entity is null)
                return SubsystemError.NotFound;

            return SubsystemMapper.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error retrieving subsystem {id}", id);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving subsystem {id}", id);
            return Error.UnknownError;
        }
    }

    public async Task<Either<SubsystemDTO, Error>> CreateAsync(SubsystemDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            var store = await _context.Store.FirstOrDefaultAsync(e => e.ShortId == dto.StoreId);
            if (store is null)
                return SubsystemError.StoreNotFound;

            var existingByAPIKey = await _context.Subsystems
                .FirstOrDefaultAsync(s => s.APIKey == dto.APIKey);
            
            if (existingByAPIKey is not null)
                return SubsystemError.APIKeyAlreadyExists;

            var entity = dto.DTOToModel();
            entity.Store = store;

            _context.Subsystems.Add(entity);
            await _context.SaveChangesAsync();

            var result = SubsystemMapper.ModelToDTO(entity);
            return result;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating subsystem: {@dto}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating subsystem: {@dto}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<SubsystemDTO, Error>> UpdateAsync(SubsystemDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Subsystems
                .Include(s => s.Store)
                .FirstOrDefaultAsync(s => s.ShortId == dto.ShortId);

            if (entity is null)
                return SubsystemError.NotFound;

            if (dto.StoreId != entity.StoreId)
            {
                var store = await _context.Store.FindAsync(dto.StoreId);
                if (store is null)
                    return SubsystemError.StoreNotFound;
            }

            if (dto.MachineName != entity.MachineName || dto.StoreId != entity.StoreId)
            {
                var existingByPos = await _context.Subsystems
                    .FirstOrDefaultAsync(s => 
                        s.StoreId == dto.StoreId && 
                        s.MachineName == dto.MachineName && 
                        s.Id != entity.Id);
                
                if (existingByPos is not null)
                    return SubsystemError.PosNumberAlreadyExists;
            }

            if (dto.APIKey != entity.APIKey)
            {
                var existingByAPIKey = await _context.Subsystems
                    .FirstOrDefaultAsync(s => s.APIKey == dto.APIKey && s.Id != entity.Id);
                
                if (existingByAPIKey is not null)
                    return SubsystemError.APIKeyAlreadyExists;
            }

            // Update entity
            entity.StoreId = dto.StoreId;
            entity.Description = dto.Description;
            entity.MachineName = dto.MachineName;
            entity.Version = dto.Version;
            entity.IsActive = dto.IsActive ?? false;
            entity.APIKey = dto.APIKey;

            await _context.SaveChangesAsync();

            // Get updated entity with relations
            var updatedEntity = await _context.Subsystems
                .Include(s => s.Store)
                .FirstOrDefaultAsync(s => s.Id == entity.Id);

            return SubsystemMapper.ModelToDTO(updatedEntity!);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating subsystem: {@dto}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating subsystem: {@dto}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> DeleteAsync(SubsystemDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Subsystems
                .FirstOrDefaultAsync(s => s.ShortId == dto.ShortId);

            if (entity is null)
                return SubsystemError.NotFound;

            // Prevent deletion of active subsystems
            if (entity.IsActive)
                return SubsystemError.CannotDeleteActiveSubsystem;

            // Check for dependencies (if any)
            // Example: Check if subsystem has any related data
            
            _context.Subsystems.Remove(entity);
            await _context.SaveChangesAsync();

            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting subsystem: {@dto}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting subsystem: {@dto}", dto);
            return Error.UnknownError;
        }
    }

    // Additional service methods

    public async Task<Either<SubsystemDTO, Error>> GetByAPIKeyAsync(Guid apiKey)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Subsystems
                .Include(s => s.Store)
                .FirstOrDefaultAsync(s => s.APIKey == apiKey);

            if (entity is null)
                return SubsystemError.NotFound;

            if (!entity.IsActive)
                return SubsystemError.InvalidAPIKey;

            return SubsystemMapper.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error retrieving subsystem by API Key: {apiKey}", apiKey);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving subsystem by API Key: {apiKey}", apiKey);
            return Error.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<SubsystemDTO>, Error>> GetByStoreIdAsync(int storeId)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entities = await _context.Subsystems
                .Where(s => s.StoreId == storeId)
                .AsNoTracking()
                .ToListAsync();

            if (entities.Count == 0)
                return Left(Enumerable.Empty<SubsystemDTO>());

            return entities
                .Select(SubsystemMapper.ModelToDTO)
                .ToList();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error retrieving subsystems for store {storeId}", storeId);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving subsystems for store {storeId}", storeId);
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> ToggleActiveStatusAsync(int id)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Subsystems
                .FirstOrDefaultAsync(s => s.ShortId == id);

            if (entity is null)
                return SubsystemError.NotFound;

            entity.IsActive = !entity.IsActive;
            await _context.SaveChangesAsync();

            Logger.LogInformation("Subsystem {id} toggled active status to {status}", 
                id, entity.IsActive);

            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error toggling subsystem {id} active status", id);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error toggling subsystem {id} active status", id);
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> ValidateAPIKeyAsync(Guid apiKey)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var exists = await _context.Subsystems
                .AnyAsync(s => s.APIKey == apiKey && s.IsActive);

            return exists;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error validating API Key: {apiKey}", apiKey);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error validating API Key: {apiKey}", apiKey);
            return Error.UnknownError;
        }
    }
}