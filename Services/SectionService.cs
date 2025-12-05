
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public static class SectionError
{
    public static readonly Error NotFound = new Error(
        "Section.NotFound", "Seção inexistente");
}

public class SectionService(IDbContextFactory<ApiContext> ContextFactory, ILogger<SectionService> Logger) : IService<SectionDTO>
{
    public async Task<Either<SectionDTO, Error>> CreateAsync(SectionDTO dto)
    {
        try
        {
            using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = Section.DTOToModel(dto);

            await _context.Section.AddAsync(entity);
            await _context.SaveChangesAsync();
            return Section.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating section: {dto}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating section: {dto}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> DeleteAsync(int id)
    {
        try
        {
            using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Section.FirstOrDefaultAsync(e => e.ShortId == id);
            if (entity == null)
                return SectionError.NotFound;

            _context.Section.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting section with ID {}", id);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting section with ID {}", id);
            return Error.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<SectionDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.Section.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                entity = entity.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    (c.Description != null && c.Description.Contains(filter.Search))
                );
            }
            
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(Section), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(Section), property.Type);

                entity = (IQueryable<Section>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Include(s => s.Groups).ThenInclude(g => g.Items)
                .Select(c => Section.ModelToDTO(c))
                .Skip(0)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable sections.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all sections");
            return Error.UnknownError;
        }
    }

    public async Task<Either<SectionDTO, Error>> GetByIdAsync(int id)
    {
        try
        {
            using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Section.Where(e => e.ShortId == id).FirstOrDefaultAsync();

            if (entity is null)
                return SectionError.NotFound;

            return Section.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error retrieving section with ID {}", id);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving section with ID {}", id);
            return Error.UnknownError;
        }
    }

    public async Task<Either<IQueryable<SectionDTO>, Error>> GetFilteredQuerableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Section.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(c =>
                    c.Description.Contains(filter.Search)
                );
            }
            return Left(query.Select(c => Section.ModelToDTO(c)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable sections.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving filtered queryable sections");
            return Error.UnknownError;
        }
    }

    public async Task<Either<IQueryable<SectionDTO>, Error>> GetQuerableAsync()
    {
        try
        {
            using var _context = await ContextFactory.CreateDbContextAsync();
            var res = _context.Section.AsNoTracking().Select(C => Section.ModelToDTO(C)).AsQueryable();   
            return Left(res);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable sections.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all sections");
            return Error.UnknownError;
        }
    }

    public async Task<Either<SectionDTO, Error>> UpdateAsync(object id, SectionDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Section.FindAsync(id);
            if (entity == null)
                return SectionError.NotFound;

            entity.SetFromDTO(dto);
            await _context.SaveChangesAsync();
            return Section.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating section: {dto}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating section: {dto}", dto);
            return Error.UnknownError;
        }
    }
}