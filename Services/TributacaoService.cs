using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;
public class TributacaoService (IDbContextFactory<ApiContext> ContextFactory, ILogger<TributacaoService> Logger) : IService<TributacaoDTO>
{
    public async Task<Either<TributacaoDTO, Error>> CreateAsync(TributacaoDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.Tributacao.AnyAsync(e => e.Id == dto.Id))
                return new Error("TributacaoService.CreateAsync", "Essa tributação já existe");
            
            var entity = dto.DTOToModel();

            await _context.Tributacao.AddAsync(entity);
            await _context.SaveChangesAsync();

            return dto;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating Tributacao: {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating Tributacao: {}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> DeleteAsync(TributacaoDTO dto)
    {
        try
        {
            using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Tributacao.FindAsync(dto.Id);
            if (entity == null)
                return new Error("TributacaoService.DeleteAsync", "Essa tributação já não existe");

            _context.Tributacao.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting Tributacao {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting Tributacao {}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<TributacaoDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        try
        { 
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.Tributacao
                .Include(e => e.TabelaAEntrada)
                .Include(e => e.TabelaASaida)
                .Include(e => e.TabelaBEntrada)
                .Include(e => e.TabelaBSaida)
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
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all Tributacao");
            return Error.UnknownError;
        }
    }

    public Task<Either<TributacaoDTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<TributacaoDTO>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Tributacao
                .Include(e => e.TabelaAEntrada)
                .Include(e => e.TabelaASaida)
                .Include(e => e.TabelaBEntrada)
                .Include(e => e.TabelaBSaida)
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
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all Tributacaos");
            return Error.UnknownError;
        }
    }

    public Task<Either<IQueryable<TributacaoDTO>, Error>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<TributacaoDTO, Error>> UpdateAsync(TributacaoDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Tributacao
                .Include(e => e.TabelaAEntrada)
                .Include(e => e.TabelaASaida)
                .Include(e => e.TabelaBEntrada)
                .Include(e => e.TabelaBSaida)
                .Where( e => e.Id == dto.Id).FirstAsync();

            if (entity == null)
                return new Error("TributacaoService.UpdateAsync", "Essa tributação já existe");

            entity.SetFromDTO(dto);

            await _context.SaveChangesAsync();

            return entity.ModelToDTO();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating Tributacao {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating Tributacao {}", dto);
            return Error.UnknownError;
        }
    }
}