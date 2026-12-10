using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public class SimilarService(IDbContextFactory<ApiContext> ContextFactory, ILogger<SimilarService> Logger) : IService<SimilarDTO>
{
    public async Task<Either<SimilarDTO, ErrorDomain>> CreateAsync(SimilarDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.Similar.AnyAsync(e => e.Description.Trim().ToLower().Equals(dto.Description.Trim().ToLower())))
                return ErrorDomain.Exists;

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

    public async Task<Either<IEnumerable<SimilarDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        try
        { 
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.Similar
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var hasValidGuid = Guid.TryParse(filter.Search, out Guid storeId);

                entity = entity.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    (c.Description != null && c.Description.Contains(filter.Search))
                );
            }
            
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(Product), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(Similar), property.Type);

                entity = (IQueryable<Similar>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Select(c => Similar.ModelToDTO(c))
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing Similar.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all Similar");
            return ErrorDomain.UnknownError;
        }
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
                return ErrorDomain.NotFound;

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
