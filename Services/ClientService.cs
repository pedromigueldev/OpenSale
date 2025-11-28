using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public static class ClientError
{
    public static readonly Error DocumentExists = new Error(
        "ClientError.SameUser", "Documento já existe em sistema");
    
    public static readonly Error NotFound = new Error(
        "ClientError.NotFound", "Cliente não existe no sistema");
}

public class ClientService(IDbContextFactory<ApiContext> ContextFactory, ILogger<ClientService> Logger) : IService<ClientDTO>
{
    public async Task<Either<IEnumerable<ClientDTO>, Error>> GetAllAsync(QueryFilter filter)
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

            return await clients
                .Select(c => Client.ToDTO(c))
                .Skip(filter.Page)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing clients.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all clients");
            return Error.UnknownError;
        }
    }
    public async Task<Either<IQueryable<ClientDTO>, Error>> GetQuerableAsync()
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var res = _context.Client.AsNoTracking().Select(C => Client.ToDTO(C)).AsQueryable();
            return Left(res);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable clients.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all clients");
            return Error.UnknownError;
        }
    }

    public async Task<Either<IQueryable<ClientDTO>, Error>> GetFilteredQuerableAsync(QueryFilter filter)
    {
        try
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
            return Left(query.Select(c => Client.ToDTO(c)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable clients.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all clients");
            return Error.UnknownError;
        }
    }

    public async Task<Either<ClientDTO, Error>> GetByIdAsync(int id)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var client = await _context.Client.Where(e => e.ShortId == id).FirstOrDefaultAsync();

            if (client is null)
                return ClientError.NotFound;

            return Client.ToDTO(client);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Error retrieving client of id {id} due to DB.", id);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving client of id {id}", id);
            return Error.UnknownError;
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
    public async Task<Either<ClientDTO, Error>> UpdateAsync(object id, ClientDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var client = await _context.Client.FindAsync(id);
            if (client == null)
                return ClientError.NotFound;

            client.FromDTO(dto);
            await _context.SaveChangesAsync();
            return Client.ToDTO(client);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating client with ID {ClientId}", id);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating client with ID {ClientId}", id);
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> DeleteAsync(int id)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var client = await _context.Client.Where(e => e.ShortId == id).FirstOrDefaultAsync();
            if (client == null)
                return ClientError.NotFound;

            _context.Client.Remove(client);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting client with ID {ClientId}", id);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting client with ID {ClientId}", id);
            return Error.UnknownError;
        }
    }
}   