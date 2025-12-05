
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public class GroupService(IDbContextFactory<ApiContext> ContextFactory, ILogger<GroupService> Logger) : IService<GroupDTO>
{
    public async Task<Either<GroupDTO, Error>> CreateAsync(GroupDTO dto)
    {
     try
        {
            Console.WriteLine("Section: " + dto.SectionId);    
            using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = Group.DTOToModel(dto);

            await _context.Group.AddAsync(entity);
            await _context.SaveChangesAsync();
            return Group.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating group: {dto}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating group: {dto}", dto);
            return Error.UnknownError;
        }   
    }

    public Task<Either<bool, Error>> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<GroupDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<GroupDTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<GroupDTO>, Error>> GetFilteredQuerableAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<GroupDTO>, Error>> GetQuerableAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Either<GroupDTO, Error>> UpdateAsync(object id, GroupDTO dto)
    {
        throw new NotImplementedException();
    }
}