
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public static class BrandError
{
    public static readonly Error BrandExists = new Error(
        "BrandError.SameEntity", "Marca já cadastrada.");
    
    public static readonly Error NotFound = new Error(
        "BrandError.NotFound", "Entidade inexistente");
}
public class BrandService (IDbContextFactory<ApiContext> ContextFactory, ILogger<BrandService> Logger) : IService<BrandDTO>
{
    public async Task<Either<BrandDTO, Error>> CreateAsync(BrandDTO dto)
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
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating supplier: {dto}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> DeleteAsync(BrandDTO dto)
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
            Logger.LogError(ex, "Database error deleting store {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting store {}", dto);
            return Error.UnknownError;
        }
    }

    public Task<Either<IEnumerable<BrandDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<BrandDTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

        public async Task<Either<IQueryable<BrandDTO>, Error>> GetFilteredQuerableAsync(QueryFilter filter)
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
                return Error.DataBaseError;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error retrieving all brands");
                return Error.UnknownError;
            }
        }


    public Task<Either<IQueryable<BrandDTO>, Error>> GetQuerableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<BrandDTO, Error>> UpdateAsync(BrandDTO dto)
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
            Logger.LogError(ex, "Database error updating supplier {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating supplier {}", dto);
            return Error.UnknownError;
        }
    }
}