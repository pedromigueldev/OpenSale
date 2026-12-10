
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Extensions;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public static class SubgroupError
{
    public static readonly ErrorDomain NotFound = new ErrorDomain(
        "SubgroupError.NotFound", "Subgrupo inexistente");
}

public class SubgroupService(IDbContextFactory<ApiContext> ContextFactory, ILogger<SubgroupService> Logger) : IService<SubgroupDTO>
{
    public async Task<Either<SubgroupDTO, ErrorDomain>> CreateAsync(SubgroupDTO dto)
    {
        try
        {
            using var _context = await ContextFactory.CreateDbContextAsync();
            if (Guid.Empty == dto.GroupId)
                return SubgroupError.NotFound;

            var group = await _context.Group.FindAsync(dto.GroupId);
            if (group is null)
                return SubgroupError.NotFound;
            
            dto.Group = Group.ModelToDTO(group);
            var entity = Subgroup.DTOToModel(dto);

            await _context.Subgroup.AddAsync(entity);
            await _context.SaveChangesAsync();
            return Subgroup.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating subgroup: {dto}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating subgroup: {dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(SubgroupDTO dto)
    {
        try
        {
            using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Subgroup.FindAsync(dto.Id);
            if (entity == null)
                return SubgroupError.NotFound;

            _context.Subgroup.Remove(entity);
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

    public async Task<Either<IEnumerable<SubgroupDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.Subgroup.AsNoTracking().Where(p => p.GroupId != Guid.Empty).AsQueryable();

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
                        Filter<GroupDTO>(var Id) => ("GroupId", Id),
                        _ => throw new InvalidCastException()
                    });
            }
            
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(Subgroup), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(Subgroup), property.Type);

                entity = (IQueryable<Subgroup>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Select(c => Subgroup.ModelToDTO(c))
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

    public Task<Either<SubgroupDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<SubgroupDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<SubgroupDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<SubgroupDTO, ErrorDomain>> UpdateAsync(SubgroupDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Subgroup.FindAsync(dto.Id);
            if (entity == null)
                return SubgroupError.NotFound;

            entity.SetFromDTO(dto);
            await _context.SaveChangesAsync();
            return Subgroup.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating section: {dto}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating section: {dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }
}