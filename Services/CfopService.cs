using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;
public class CfopService (IDbContextFactory<ApiContext> ContextFactory, ILogger<CfopService> Logger) : IService<CfopDTO>
{
    public async Task<Either<CfopDTO, Error>> CreateAsync(CfopDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.Cfop.AnyAsync(e => e.Id == dto.Id))
                return new Error("CfopService.CreateAsync", "Essa tributação já existe");
            
            var entity = dto.DTOToModel();

            await _context.Cfop.AddAsync(entity);
            await _context.SaveChangesAsync();

            return dto;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating Cfop: {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating Cfop: {}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> DeleteAsync(CfopDTO dto)
    {
        try
        {
            using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Cfop.FindAsync(dto.Id);
            if (entity == null)
                return new Error("CfopService.DeleteAsync", "Essa tributação já não existe");

            _context.Cfop.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting Cfop {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting Cfop {}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<CfopDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        try
        { 
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.Cfop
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
                var param = Expression.Parameter(typeof(Cfop), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(Cfop), property.Type);

                entity = (IQueryable<Cfop>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Select(c => c.ModelToDTO())
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing Cfop.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all Cfop");
            return Error.UnknownError;
        }
    }

    public Task<Either<CfopDTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<CfopDTO>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Cfop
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
            Logger.LogError(ex, "Database error returning queryable Cfops.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all Cfops");
            return Error.UnknownError;
        }
    }

    public Task<Either<IQueryable<CfopDTO>, Error>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<CfopDTO, Error>> UpdateAsync(CfopDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Cfop
                .Where( e => e.Id == dto.Id)
                .FirstOrDefaultAsync();

            if (entity == null)
                return new Error("CfopService.UpdateAsync", "Essa tributação já existe");

            entity.SetFromDTO(dto);

            await _context.SaveChangesAsync();

            return entity.ModelToDTO();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating Cfop {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating Cfop {}", dto);
            return Error.UnknownError;
        }
    }
}