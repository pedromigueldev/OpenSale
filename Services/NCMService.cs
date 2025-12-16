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

public class NCMService (IDbContextFactory<ApiContext> ContextFactory, ILogger<BrandService> Logger)  : IService<NcmDTO>
{
    public async Task<Either<NcmDTO, Error>> CreateAsync(NcmDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.NCM.AnyAsync(e => e.NCMId == dto.NCMId))
                return NCMError.NCMExists;
            
            await _context.NCM.AddAsync(NCM.DTOToModel(dto));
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
        throw new InvalidOperationException();
    }

    public async Task<Either<NcmDTO, Error>> GetByIdAsync(int id)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.NCM.Where(e => e.ShortId == id).FirstOrDefaultAsync();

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
            var entity = await _context.NCM.FindAsync(dto.Id);
            if (entity == null)
                return NCMError.NotFound;
            if (entity.NCMId != dto.NCMId && await _context.NCM.AnyAsync(e => e.NCMId == dto.NCMId))
                return NCMError.NCMExists;

            entity.SetFromDTO(dto);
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