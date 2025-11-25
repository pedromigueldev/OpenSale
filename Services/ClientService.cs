using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public class ClientService(IDbContextFactory<ApiContext> ContextFactory, ILogger<ClientService> Logger) : IService<ClientDTO>
{
    public async Task<IEnumerable<ClientDTO>> GetAllAsync(QueryFilter filter)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var products = _context.Client.AsQueryable();

            if (!string.IsNullOrEmpty(filter.Search))
                products = products.Where(p => p.Name == filter.Search);

            
            // Apply sorting
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(Client), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(Client), property.Type);

                products = (IQueryable<Client>)method.Invoke(null, [products, selector])!;
            }

            var res =  await products
                .Select(c => Client.ToDTO(c))
                .Skip(filter.Page)
                .Take(filter.PageSize)
                .ToListAsync();
            return res;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all clients");
            return [];
        }
    }
    public async Task<IQueryable<ClientDTO>> GetQuerableAsync()
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            return _context.Client.AsNoTracking().Select(C => Client.ToDTO(C)).AsQueryable();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all clients");
            return new List<ClientDTO>().AsQueryable();
        }
    }

    public async Task<IQueryable<ClientDTO>> GetFilteredQuerableAsync(QueryFilter filter)
    {
        var _context = await ContextFactory.CreateDbContextAsync();
        var query = _context.Client.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            query = query.Where(c =>
                c.ShortId.ToString().Contains(filter.Search) ||
                (c.Document != null && c.Document.Contains(filter.Search)) ||
                (c.ShortName != null && c.ShortName.Contains(filter.Search)) ||
                (c.Name != null && c.Name.Contains(filter.Search))
            );
        }

        if (!string.IsNullOrWhiteSpace(filter.SortBy))
        {
            var param = Expression.Parameter(typeof(Client), "x");
            var property = Expression.PropertyOrField(param, filter.SortBy);
            var selector = Expression.Lambda(property, param);

            string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

            var method = typeof(Queryable).GetMethods()
                .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                .MakeGenericMethod(typeof(Client), property.Type);

            query = (IQueryable<Client>)method.Invoke(null, [query, selector])!;
        }

        return query.Select(c => Client.ToDTO(c));
    }

    public async Task<ClientDTO?> GetByIdAsync(int id)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var client = await _context.Client.FindAsync(id);

            if (client is null)
                return null;

            return Client.ToDTO(client);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving client of id {id}", id);
            return null;
        }
    }
    public async Task<ClientDTO?> CreateAsync(ClientDTO dto)
    {
        try
        {
            // if (dto is null)
            //     return Result.Failure<ProductsDTO>(ProductsServiceErrors.NullValue);

            // if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.ReducedName))
            //     return Result.Failure<ProductsDTO>(ProductsServiceErrors.InputValidation);

            // if (dto.Prices is null)
            //     return Result.Failure<ProductsDTO>(ProductsServiceErrors.InputValidation);

            // if (dto.Inventory < 0)
            //     return Result.Failure<ProductsDTO>(ProductsServiceErrors.InputValidation);

            // if (dto.MaxDiscountPercentage < 0 || dto.MaxDiscountPercentage > 100)
            //     return Result.Failure<ProductsDTO>(ProductsServiceErrors.InputValidation);

            await using var _context = await ContextFactory.CreateDbContextAsync();
            var client = Client.ToModel(dto);

            _context.Client.Add(client);
            await _context.SaveChangesAsync();

            return dto;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating client");
            return null;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating client: {dto}", dto);
            return null;
        }
    }
    public async Task<ClientDTO?> UpdateAsync(object id, ClientDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var client = await _context.Client.FindAsync(id);
            if (client == null)
                return null;

            client.FromDTO(dto);
            await _context.SaveChangesAsync();
            return Client.ToDTO(client);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating client with ID {ClientId}", id);
            return null;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating client with ID {ClientId}", id);
            return null;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var client = await _context.Client.FindAsync(id);
            if (client == null)
                return false;

            client.Status = Status.INACTIVE;
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting client with ID {ClientId}", id);
            return false;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting client with ID {ClientId}", id);
            return false;
        }
    }
}