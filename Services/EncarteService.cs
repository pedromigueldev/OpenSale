using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public static class EncarteError
{
    public static readonly ErrorDomain SameDateRange = new ErrorDomain(
        "EncarteError.SameDateRange", "Já existe um encarte com o mesmo período de datas.");

    public static readonly ErrorDomain NotFound = new ErrorDomain(
        "EncarteError.NotFound", "Encarte inexistente");
}

public class EncarteService(IDbContextFactory<ApiContext> ContextFactory, ILogger<EncarteService> Logger) : IService<EncarteDTO>
{
    public async Task<Either<IEnumerable<EncarteDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var encartes = _context.Encarte
                .Include(e => e.EncarteStores)
                    .ThenInclude(e => e.Store)
                .Include(e => e.Items)
                    .ThenInclude(i => i.Product)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                encartes = encartes.Where(e =>
                    e.ShortId.ToString().Contains(filter.Search) ||
                    (e.Description != null && e.Description.Contains(filter.Search)) ||
                    e.StartDate.ToString("dd/MM/yyyy").Contains(filter.Search) ||
                    e.EndDate.ToString("dd/MM/yyyy").Contains(filter.Search)
                );
            }

            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(Encarte), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(Encarte), property.Type);

                encartes = (IQueryable<Encarte>)method.Invoke(null, [encartes, selector])!;
            }

            return await encartes
                .Select(e => Encarte.ModelToDTO(e))
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing encartes.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all encartes");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IQueryable<EncarteDTO>, ErrorDomain>> GetQueryableAsync()
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var res = _context.Encarte
                .Include(e => e.EncarteStores)
                    .ThenInclude(e => e.Store)
                .Include(e => e.Items)
                    .ThenInclude(i => i.Product)
                .AsNoTracking()
                .Select(e => Encarte.ModelToDTO(e))
                .AsQueryable();
            return Left(res);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable encartes.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all encartes");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IQueryable<EncarteDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Encarte
                .Include(e => e.EncarteStores)
                    .ThenInclude(e => e.Store)
                .Include(e => e.Items)
                    .ThenInclude(i => i.Product)
                        .ThenInclude(i => i.TaxClassification)
                            .ThenInclude( t => t!.TableA)
                .Include(e => e.Items)
                    .ThenInclude(i => i.Product)
                        .ThenInclude(i => i.TaxClassification)
                            .ThenInclude( t => t!.TableB)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(e =>
                    e.ShortId.ToString().Contains(filter.Search) ||
                    (e.Description != null && e.Description.Contains(filter.Search)) ||
                    e.StartDate.ToString("dd/MM/yyyy").Contains(filter.Search) ||
                    e.EndDate.ToString("dd/MM/yyyy").Contains(filter.Search)
                );
            }
            return Left(query.Select(e => Encarte.ModelToDTO(e)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable encartes.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all encartes");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<EncarteDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var encarte = await _context.Encarte
                .Include(e => e.EncarteStores)
                    .ThenInclude(e => e.Store)
                .Include(e => e.Items)
                    .ThenInclude(i => i.Product)
                .Where(e => e.ShortId == id)
                .FirstOrDefaultAsync();

            if (encarte is null)
                return EncarteError.NotFound;

            return Encarte.ModelToDTO(encarte);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Error retrieving encarte of id {id} due to DB.", id);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving encarte of id {id}", id);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<EncarteDTO, ErrorDomain>> CreateAsync(EncarteDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            var encarte = Encarte.DTOToModel(dto);

            // Set status to PENDING if StartDate is in the future, otherwise ACTIVE
            if (encarte.StartDate.Date > DateTime.UtcNow.Date)
            {
                encarte.EncarteStatus = Status.PENDING;
            }
            else
            {
                encarte.EncarteStatus = Status.ACTIVE;
            }

            foreach (var encarteDTO in dto.EncarteStores)
            {
                var store = await _context.Store.FindAsync(encarteDTO.StoreId);
                if (store != null)
                {
                    encarte.EncarteStores.Add(new ()
                    {
                        Store = store
                    });
                }
            }

            foreach (var dtoItem in dto.Items)
            {
                var product = await _context.Product.FindAsync(dtoItem.ProductId);
                if (product != null)
                {
                    encarte.Items.Add(new EncarteItem
                    {
                        Price = dtoItem.Price,
                        Product = product
                    });
                }
            }

            await _context.Encarte.AddAsync(encarte);
            await _context.SaveChangesAsync();

            return Encarte.ModelToDTO(encarte);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating encarte");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating encarte: {dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<EncarteDTO, ErrorDomain>> UpdateAsync(EncarteDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var encarte = await _context.Encarte
                .Include(e => e.EncarteStores)
                    .ThenInclude(e => e.Store)
                .Include(e => e.Items)
                    .ThenInclude(i => i.Product)
                .Where(e => e.Id == dto.Id)
                .FirstOrDefaultAsync();

            if (encarte == null)
                return EncarteError.NotFound;

            if (await _context.Encarte.AnyAsync(e =>
                e.Id != dto.Id &&
                e.StartDate <= dto.EndDate && e.EndDate >= dto.StartDate))
            {
                return EncarteError.SameDateRange;
            }

            encarte.Items.Clear();
            foreach (var dtoItem in dto.Items)
            {
                var product = await _context.Product.FindAsync(dtoItem.ProductId);
                if (product != null)
                {
                    var newItem = new EncarteItem
                    {
                        Price = dtoItem.Price,
                        Product = product
                    };
                    encarte.Items.Add(newItem);
                }
            }

            encarte.EncarteStores.Clear();
            foreach (var encarteDTO in dto.EncarteStores)
            {
                var store = await _context.Store.FindAsync(encarteDTO.StoreId);
                if (store != null)
                    encarte.EncarteStores.Add(new EncarteStore ()
                    {
                        Store = store
                    });
            }
            encarte.SetFromDTO(dto);
            await _context.SaveChangesAsync();
            return Encarte.ModelToDTO(encarte);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating encarte {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating encarte {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(EncarteDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var encarte = await _context.Encarte.FindAsync(dto.Id);
            if (encarte == null)
                return EncarteError.NotFound;

            _context.Encarte.Remove(encarte);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting encarte {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting encarte {}", dto);
            return ErrorDomain.UnknownError;
        }
    }
}
