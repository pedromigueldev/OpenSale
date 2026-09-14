using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public static class SimilarError
{
    public static readonly ErrorDomain SimilarExists = new ErrorDomain(
        "SimilarError.SameEntity", "Grupo similar já cadastrado.");

    public static readonly ErrorDomain NotFound = new ErrorDomain(
        "SimilarError.NotFound", "Entidade inexistente");
}

public class SimilarService(IDbContextFactory<ApiContext> ContextFactory, ILogger<SimilarService> Logger) : IService<SimilarDTO>
{
    public async Task<Either<SimilarDTO, ErrorDomain>> CreateAsync(SimilarDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.Similar.AnyAsync(e => e.Description.Trim().ToLower().Equals(dto.Description.Trim().ToLower())))
                return SimilarError.SimilarExists;

            var entity = new Similar
            {
                Description = dto.Description
            };

            if (dto.Products != null && dto.Products.Any())
            {
                var productIds = dto.Products.Select(p => p.Id).ToList();
                var products = await _context.Product
                    .Where(p => productIds.Contains(p.Id))
                    .ToListAsync();

                foreach (var product in products)
                {
                    _context.Attach(product);
                    entity.Products.Add(product);
                }
            }

            _context.Similar.Add(entity);
            await _context.SaveChangesAsync();

            return Similar.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating similar: {dto}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating similar: {dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(SimilarDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Similar
                .Include(s => s.Products)
                .FirstOrDefaultAsync(s => s.Id == dto.Id);

            if (entity == null)
                return false;

            _context.Similar.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting Similar {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting Similar {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<IEnumerable<SimilarDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<SimilarDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<SimilarDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Similar.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    (c.Description != null && c.Description.Trim().ToLower().Contains(filter.Search.Trim().ToLower()))
               );
            }
            return Left(query.Include(p => p.Products).Select(c => Similar.ModelToDTO(c)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable similars.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all similars");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<IQueryable<SimilarDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<SimilarDTO, ErrorDomain>> UpdateAsync(SimilarDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Similar
                .Include(s => s.Products)
                .FirstOrDefaultAsync(s => s.Id == dto.Id);

            if (entity == null)
                return SimilarError.NotFound;

            entity.Description = dto.Description ?? string.Empty;

            entity.Products.Clear();

            if (dto.Products != null && dto.Products.Any())
            {
                var productIds = dto.Products.Select(p => p.Id).ToList();
                var products = await _context.Product
                    .Where(p => productIds.Contains(p.Id))
                    .ToListAsync();

                foreach (var product in products)
                {
                    _context.Attach(product);
                    entity.Products.Add(product);
                }
            }

            await _context.SaveChangesAsync();
            return Similar.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating Similar {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating Similar {}", dto);
            return ErrorDomain.UnknownError;
        }
    }
}
