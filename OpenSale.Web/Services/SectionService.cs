
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public static class SectionError
{
    public static readonly ErrorDomain NotFound = new ErrorDomain(
        "Section.NotFound", "Seção inexistente");
}

public class SectionService(IDbContextFactory<ApiContext> ContextFactory, ILogger<SectionService> Logger) : IService<SectionDTO>
{
    public async Task<Either<SectionDTO, ErrorDomain>> CreateAsync(SectionDTO dto)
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating section: {dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(SectionDTO dto)
    {
        try
        {
            using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Section.FindAsync(dto.Id);
            if (entity == null)
                return SectionError.NotFound;

            _context.Section.Remove(entity);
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

    public async Task<Either<IEnumerable<SectionDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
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

    public async Task<Either<SectionDTO, ErrorDomain>> GetByIdAsync(int id)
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving section with ID {}", id);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IQueryable<SectionDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving filtered queryable sections");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IQueryable<SectionDTO>, ErrorDomain>> GetQueryableAsync()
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all sections");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<SectionDTO, ErrorDomain>> UpdateAsync(SectionDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Section.FindAsync(dto.Id);
            if (entity == null)
                return SectionError.NotFound;

            entity.SetFromDTO(dto);
            await _context.SaveChangesAsync();
            return Section.ModelToDTO(entity);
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