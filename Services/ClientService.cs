using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;
public class ClientService(IDbContextFactory<ApiContext> ContextFactory, ILogger<ClientService> Logger) : IService<ClientDTO>
{
    public async Task<IEnumerable<ClientDTO>> GetAllAsync()
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var products = await _context.Client.AsNoTracking().Select(C => Client.ToDTO(C)).ToListAsync();
            return products;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all clients");
            return [];
        }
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
    public async Task<ClientDTO?> UpdateAsync(int id, ClientDTO dto)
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