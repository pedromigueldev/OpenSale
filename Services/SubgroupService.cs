
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public class SubgroupService(IDbContextFactory<ApiContext> ContextFactory, ILogger<SubgroupService> Logger) : IService<SubgroupDTO>
{
    public async Task<Either<SubgroupDTO, Error>> CreateAsync(SubgroupDTO dto)
    {
        try
        {
            using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = Subgroup.DTOToModel(dto);

            await _context.Subgroup.AddAsync(entity);
            await _context.SaveChangesAsync();
            return Subgroup.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating subgroup: {dto}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating subgroup: {dto}", dto);
            return Error.UnknownError;
        }
    }

    public Task<Either<bool, Error>> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<SubgroupDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<SubgroupDTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<SubgroupDTO>, Error>> GetFilteredQuerableAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<SubgroupDTO>, Error>> GetQuerableAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Either<SubgroupDTO, Error>> UpdateAsync(object id, SubgroupDTO dto)
    {
        throw new NotImplementedException();
    }
}