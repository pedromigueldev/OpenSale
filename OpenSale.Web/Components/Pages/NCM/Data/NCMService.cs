using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.Components.Pages.NCM.Data;

public static class NCMError
{
    public static readonly ErrorDomain NCMExists = new ErrorDomain(
        "NCMError.SameEntity", "NCM já cadastrado.");
    
    public static readonly ErrorDomain NotFound = new ErrorDomain(
        "NCMError.NotFound", "Entidade inexistente");
}

public class NCMService (IDbContextFactory<ApiContext> ContextFactory, ILogger<NCMService> Logger) : IService<NcmDTO>
{
    public async Task<Either<NcmDTO, ErrorDomain>> CreateAsync(NcmDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.NCM.AnyAsync(e => e.NCMId == dto.NCMId))
                return NCMError.NCMExists;
            
            var entity = NCM.DTOToModel(dto);

            foreach (var ncmDto in dto.Cests)
            {
                var existingCEST = await _context.Cest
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating NCM: {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(NcmDTO dto)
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting ncm {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<NcmDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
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
            Logger.LogError(ex, "Database error listing NCM.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all NCM");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<NcmDTO, ErrorDomain>> GetByIdAsync(int id)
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving ncm {}", id);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IQueryable<NcmDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.NCM.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim();

                query = query.Where(c =>
                    EF.Functions.ILike(c.Description, $"%{search}%") ||
                    EF.Functions.ILike(c.Version,  $"%{search}%") ||
                    EF.Functions.ILike(c.NCMId,  $"{search}%")
                );
            }
            return Left(query.Select(c => NCM.ModelToDTO(c)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable NCMs.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all NCMs");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<IQueryable<NcmDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<NcmDTO, ErrorDomain>> UpdateAsync(NcmDTO dto)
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
                    var ncm = await _context.Cest.FindAsync(child.Id)
                            ?? CEST.Data.Cest.DTOToModel(child);

                    entity.Cests.Add(ncm);
                }
            }

            await _context.SaveChangesAsync();

            return NCM.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating NCM {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating NCM {}", dto);
            return ErrorDomain.UnknownError;
        }
    }
}