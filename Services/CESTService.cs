
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public static class CESTError
{
    public static readonly Error CESTExists = new Error(
        "CESTError.SameEntity", "Marca já cadastrada.");

    public static readonly Error NotFound = new Error(
        "CESTError.NotFound", "Entidade inexistente");
}

public class CESTService(IDbContextFactory<ApiContext> ContextFactory, ILogger<BrandService> Logger) : IService<CESTDTO>
{
    public async Task<Either<CESTDTO, Error>> CreateAsync(CESTDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.Cest.AnyAsync(e => e.Description.Trim().ToLower().Equals(dto.Description.Trim().ToLower())))
                return CESTError.CESTExists;

            var entity = CEST.DTOToModel(dto);

            _context.Cest.Add(entity);
            await _context.SaveChangesAsync();

            return dto;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating CEST: {dto}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating CEST: {dto}", dto);
            return Error.UnknownError;
        }
    }

    public Task<Either<bool, Error>> DeleteAsync(CESTDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<CESTDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<CESTDTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<CESTDTO>, Error>> GetFilteredQuerableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Cest.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    (c.Description != null && c.Description.Trim().ToLower().Contains(filter.Search.Trim().ToLower()))
                );
            }
            return Left(query.Select(c => CEST.ModelToDTO(c)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable CESTs.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all CESTs");
            return Error.UnknownError;
        }
    }

    public Task<Either<IQueryable<CESTDTO>, Error>> GetQuerableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<CESTDTO, Error>> UpdateAsync(CESTDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Cest.FindAsync(dto.Id);
            if (entity == null)
                return CESTError.NotFound;
            if (entity.CestId != dto.CestId && await _context.Cest.AnyAsync(e => e.CestId == dto.CestId))
                return CESTError.CESTExists;

            entity.SetFromDTO(dto);
            await _context.SaveChangesAsync();

            return CEST.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating CEST {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating CEST {}", dto);
            return Error.UnknownError;
        }
    }
}