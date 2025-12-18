using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public static class NCMError
{
    public static readonly Error NCMExists = new Error(
        "NCMError.SameEntity", "NCM já cadastrado.");
    
    public static readonly Error NotFound = new Error(
        "NCMError.NotFound", "Entidade inexistente");
}

public class NCMService (IDbContextFactory<ApiContext> ContextFactory, ILogger<BrandService> Logger) : IService<NcmDTO>
{
    public async Task<Either<NcmDTO, Error>> CreateAsync(NcmDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.NCM.AnyAsync(e => e.NCMId == dto.NCMId))
                return NCMError.NCMExists;
            
            var entity = NCM.DTOToModel(dto);

            foreach (var ncmDto in dto.Cests)
            {
                var existingCEST = await _context.CEST
                    .FirstOrDefaultAsync(n => n.Id == ncmDto.Id);
                
                if (existingCEST != null)
                {
                    entity.Cests.Add(existingCEST);
                }
            }

            await _context.NCM.AddAsync(entity);
            await _context.SaveChangesAsync();

            return dto;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating NCM: {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating NCM: {}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> DeleteAsync(NcmDTO dto)
    {
        try
        {
            using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.NCM.FindAsync(dto.Id);
            if (entity == null)
                return NCMError.NotFound;

            _context.NCM.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting ncm {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting ncm {}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<NcmDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        try
        { 
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.NCM.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                entity = entity.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    (c.NCMId != null && c.NCMId.Contains(filter.Search)) ||
                    (c.Description != null && c.Description.Contains(filter.Search))
                );
            }
            
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(NCM), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(NCM), property.Type);

                entity = (IQueryable<NCM>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Select(c => NCM.ModelToDTO(c))
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing suppliers.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all suppliers");
            return Error.UnknownError;
        }
    }

    public async Task<Either<NcmDTO, Error>> GetByIdAsync(int id)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.NCM.Include(e => e.Cests).Where(e => e.ShortId == id).FirstOrDefaultAsync();

            if (entity is null)
                return NCMError.NotFound;

            return NCM.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Error retrieving ncm {}.", id);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving ncm {}", id);
            return Error.UnknownError;
        }
    }

    public async Task<Either<IQueryable<NcmDTO>, Error>> GetFilteredQuerableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.NCM.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim();

                query = query.Where(c =>
                    c.Description != null &&
                    EF.Functions.ILike(c.Description, $"%{search}%") ||
                    EF.Functions.ILike(c.NCMId,  $"%{search}%") ||
                    EF.Functions.ILike(c.Version,  $"%{search}%")
                );

                if (int.TryParse(search, out var intValue))
                {
                    query = query.Where(c =>
                        c.ShortId == intValue
                    );
                }
            }
            return Left(query.Select(c => NCM.ModelToDTO(c)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable NCMs.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all NCMs");
            return Error.UnknownError;
        }
    }

    public Task<Either<IQueryable<NcmDTO>, Error>> GetQuerableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<NcmDTO, Error>> UpdateAsync(NcmDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.NCM.Include(e => e.Cests).Where( e => e.Id == dto.Id).FirstAsync();
            if (entity == null)
                return NCMError.NotFound;
            if (entity.NCMId != dto.NCMId && await _context.NCM.AnyAsync(e => e.NCMId == dto.NCMId))
                return NCMError.NCMExists;

            entity.SetFromDTO(dto);

            var toRemove = entity.Cests
                .Where(e => !dto.Cests.Any(d => d.Id == e.Id))
                .ToList();

            foreach (var cest in toRemove)
                entity.Cests.Remove(cest);

            foreach (var child in dto.Cests)
            {
                if (!entity.Cests.Any(e => e.Id == child.Id))
                {
                    var ncm = await _context.CEST.FindAsync(child.Id)
                            ?? CEST.DTOToModel(child);

                    entity.Cests.Add(ncm);
                }
            }

            await _context.SaveChangesAsync();

            return NCM.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating NCM {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating NCM {}", dto);
            return Error.UnknownError;
        }
    }
}