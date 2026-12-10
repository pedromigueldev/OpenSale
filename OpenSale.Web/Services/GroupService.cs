
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Extensions;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public static class GroupError
{
    public static readonly ErrorDomain NotFound = new ErrorDomain(
        "GroupError.NotFound", "Grupo inexistente");
}

public class GroupService(IDbContextFactory<ApiContext> ContextFactory, ILogger<GroupService> Logger) : IService<GroupDTO>
{
    public async Task<Either<GroupDTO, ErrorDomain>> CreateAsync(GroupDTO dto)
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating group: {dto}", dto);
            return ErrorDomain.UnknownError;
        }   
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(GroupDTO dto)
    {
        try
        {
            using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Group.FindAsync(dto.Id);
            if (entity == null)
                return GroupError.NotFound;

            _context.Group.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting section {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting section {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<GroupDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.Group.AsNoTracking().Where(p => p.SectionId != Guid.Empty).AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                entity = entity.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    (c.Description != null && c.Description.Contains(filter.Search))
                );
            }

            if (!filter.HasFKs.IsNullOrEmpty())
            {
                entity = entity.HasFks(filter.HasFKs, e => e switch
                    {
                        Filter<SectionDTO>(var Id) => ("SectionId", Id),
                        _ => throw new InvalidCastException()
                    });
            }
                
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(Group), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(Group), property.Type);

                entity = (IQueryable<Group>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Select(c => Group.ModelToDTO(c))
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable sections.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all sections");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<GroupDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<GroupDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<GroupDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<GroupDTO, ErrorDomain>> UpdateAsync(GroupDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Group.FindAsync(dto.Id);
            if (entity == null)
                return GroupError.NotFound;

            entity.SetFromDTO(dto);
            await _context.SaveChangesAsync();
            return Group.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating group: {dto}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating group: {dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }
}