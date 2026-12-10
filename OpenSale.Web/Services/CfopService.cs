using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;
public class CfopService (IDbContextFactory<ApiContext> ContextFactory, ILogger<CfopService> Logger) : IService<CfopDTO>
{
    public async Task<Either<CfopDTO, ErrorDomain>> CreateAsync(CfopDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.Cfop.AnyAsync(e => e.Id == dto.Id))
                return new ErrorDomain("CfopService.CreateAsync", "Essa tributação já existe");
            
            var entity = dto.DTOToModel();

            await _context.Cfop.AddAsync(entity);
            await _context.SaveChangesAsync();

            return dto;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating Cfop: {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating Cfop: {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(CfopDTO dto)
    {
        try
        {
            using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Cfop.FindAsync(dto.Id);
            if (entity == null)
                return new ErrorDomain("CfopService.DeleteAsync", "Essa tributação já não existe");

            _context.Cfop.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting Cfop {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting Cfop {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<CfopDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all Cfop");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<CfopDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<CfopDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all Cfops");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<IQueryable<CfopDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<CfopDTO, ErrorDomain>> UpdateAsync(CfopDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Cfop
                .Where( e => e.Id == dto.Id)
                .FirstOrDefaultAsync();

            if (entity == null)
                return new ErrorDomain("CfopService.UpdateAsync", "Essa tributação já existe");

            entity.SetFromDTO(dto);

            await _context.SaveChangesAsync();

            return entity.ModelToDTO();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating Cfop {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating Cfop {}", dto);
            return ErrorDomain.UnknownError;
        }
    }
}