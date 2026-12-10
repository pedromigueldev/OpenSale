using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;
public class TributacaoService (IDbContextFactory<ApiContext> ContextFactory, ILogger<TributacaoService> Logger) : IService<TributacaoDTO>
{
    public async Task<Either<TributacaoDTO, ErrorDomain>> CreateAsync(TributacaoDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.Tributacao.AnyAsync(e => e.Id == dto.Id))
                return new ErrorDomain("TributacaoService.CreateAsync", "Essa tributação já existe");
            
            var entity = dto.DTOToModel();

            await _context.Tributacao.AddAsync(entity);
            await _context.SaveChangesAsync();

            return dto;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating Tributacao: {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating Tributacao: {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(TributacaoDTO dto)
    {
        try
        {
            using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Tributacao.FindAsync(dto.Id);
            if (entity == null)
                return new ErrorDomain("TributacaoService.DeleteAsync", "Essa tributação já não existe");

            if (await _context.Product.AnyAsync(e => e.TributacaoId == entity.Id))
                return new ErrorDomain("TributacaoService.DeleteAsync", "Tributação ainda tem produtos relacionados");

            _context.Tributacao.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting Tributacao {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting Tributacao {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<TributacaoDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        try
        { 
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.Tributacao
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
                var param = Expression.Parameter(typeof(Tributacao), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(Tributacao), property.Type);

                entity = (IQueryable<Tributacao>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Select(c => c.ModelToDTO())
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing Tributacao.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all Tributacao");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<TributacaoDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Tributacao
                .Where(e => e.ShortId == id)
                .FirstOrDefaultAsync();

            if (entity is null)
                return ErrorDomain.NotFound;

            return entity.ModelToDTO();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Error retrieving id {id} due to DB.", id);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving id {id}", id);
            return ErrorDomain.UnknownError;
        }
    }   

    public async Task<Either<IQueryable<TributacaoDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Tributacao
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
            Logger.LogError(ex, "Database error returning queryable Tributacaos.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all Tributacaos");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<IQueryable<TributacaoDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<TributacaoDTO, ErrorDomain>> UpdateAsync(TributacaoDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Tributacao
                .Where( e => e.Id == dto.Id).FirstAsync();

            if (entity == null)
                return new ErrorDomain("TributacaoService.UpdateAsync", "Essa tributação já existe");

            entity.SetFromDTO(dto);

            await _context.SaveChangesAsync();

            return entity.ModelToDTO();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating Tributacao {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating Tributacao {}", dto);
            return ErrorDomain.UnknownError;
        }
    }
}