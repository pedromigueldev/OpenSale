using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;
public class ImpostoFederalService (IDbContextFactory<ApiContext> ContextFactory, ILogger<ImpostoFederalService> Logger) : IService<ImpostoFederalDTO>
{
    public async Task<Either<ImpostoFederalDTO, Error>> CreateAsync(ImpostoFederalDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.ImpostoFederal.AnyAsync(e => e.Id == dto.Id))
                return new Error("ImpostoFederalService.CreateAsync", "Essa tributação já existe");
            
            var entity = dto.DTOToModel();

            await _context.ImpostoFederal.AddAsync(entity);
            await _context.SaveChangesAsync();

            return dto;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating ImpostoFederal: {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating ImpostoFederal: {}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> DeleteAsync(ImpostoFederalDTO dto)
    {
        try
        {
            using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.ImpostoFederal.FindAsync(dto.Id);
            if (entity == null)
                return new Error("ImpostoFederalService.DeleteAsync", "Essa tributação já não existe");

            _context.ImpostoFederal.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting ImpostoFederal {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting ImpostoFederal {}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<ImpostoFederalDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        try
        { 
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.ImpostoFederal
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                entity = entity.Where(c =>
                    c.Descricao != null && c.Descricao.Contains(filter.Search) 
                );
            }
            
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(ImpostoFederal), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(ImpostoFederal), property.Type);

                entity = (IQueryable<ImpostoFederal>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Select(c => c.ModelToDTO())
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing ImpostoFederal.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all ImpostoFederal");
            return Error.UnknownError;
        }
    }

    public Task<Either<ImpostoFederalDTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<ImpostoFederalDTO>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.ImpostoFederal
                .AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim();
                query = query.Where(c => c.Descricao != null && c.Descricao.Trim().ToLower().Contains(search.ToLower()));
            }
            return Left(query.Select(c => c.ModelToDTO()));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable ImpostoFederals.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all ImpostoFederals");
            return Error.UnknownError;
        }
    }

    public Task<Either<IQueryable<ImpostoFederalDTO>, Error>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<ImpostoFederalDTO, Error>> UpdateAsync(ImpostoFederalDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.ImpostoFederal
                .Where( e => e.Id == dto.Id).FirstAsync();

            if (entity == null)
                return new Error("ImpostoFederalService.UpdateAsync", "Essa tributação já existe");

            entity.SetFromDTO(dto);

            await _context.SaveChangesAsync();

            return entity.ModelToDTO();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating ImpostoFederal {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating ImpostoFederal {}", dto);
            return Error.UnknownError;
        }
    }
}