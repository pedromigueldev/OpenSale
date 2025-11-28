using System.Linq.Expressions;
using LanguageExt;
using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Interfaces;
using OpenSale.Model;

namespace OpenSale.Services;

public static class ClientError
{
    public static readonly Error DocumentExists = new Error(
        "ClientError.SameUser", "Documento já existe em sistema");
}

public class ClientService(IDbContextFactory<ApiContext> ContextFactory, ILogger<ClientService> Logger) : IService<ClientDTO>
{
    public async Task<IEnumerable<ClientDTO>> GetAllAsync(QueryFilter filter)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var clients = _context.Client.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                clients = clients.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    (c.Document != null && c.Document.Contains(filter.Search)) ||
                    (c.ShortName != null && c.ShortName.Contains(filter.Search)) ||
                    (c.Name != null && c.Name.Contains(filter.Search))
                );
            }
            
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

                clients = (IQueryable<Client>)method.Invoke(null, [clients, selector])!;
            }

            var res =  await clients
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
        var query = _context.Client.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            query = query.Where(c =>
                c.ShortId.ToString().Contains(filter.Search) ||
                (c.Document != null && c.Document.Contains(filter.Search)) ||
                (c.ShortName != null && c.ShortName.Contains(filter.Search)) ||
                (c.Name != null && c.Name.Contains(filter.Search))
            );
        }

        return query.Select(c => Client.ToDTO(c));
    }

    public async Task<ClientDTO?> GetByIdAsync(int id)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var client = await _context.Client.Where(e => e.ShortId == id).FirstOrDefaultAsync();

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
    public async Task<Either<ClientDTO, Error>> CreateAsync(ClientDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.Client.AnyAsync(e => e.Document == dto.Document))
            {
                return ClientError.DocumentExists;
            }

            var client = Client.ToModel(dto);

            _context.Client.Add(client);
            await _context.SaveChangesAsync();

            return dto;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating client");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating client: {dto}", dto);
            return Error.UnknownError;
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
            var client = await _context.Client.Where(e => e.ShortId == id).FirstOrDefaultAsync();
            if (client == null)
                return false;

            _context.Client.Remove(client);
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