using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.Model;

namespace OpenSale.Services;

public interface ISubsystemAuthService
{
    Task<Either<Subsystem, Error>> AuthenticateAsync(string storeId, string machineName, Guid apiKey);
    Task<Either<Subsystem, Error>> AuthenticateFromHeadersAsync(HttpRequest request);
    Task<bool> IsAuthorizedAsync(string storeId, string machineName, Guid apiKey);
}

public class SubsystemAuthService(
    IDbContextFactory<ApiContext> ContextFactory,
    ILogger<SubsystemAuthService> Logger) : ISubsystemAuthService
{
    public static class AuthError
    {
        public static readonly Error InvalidCredentials = new Error(
            "AuthError.InvalidCredentials", 
            "Invalid store, machine name, or API key.");
        
        public static readonly Error SubsystemInactive = new Error(
            "AuthError.SubsystemInactive", 
            "Subsystem is inactive. Please contact administrator.");
        
        public static readonly Error StoreNotFound = new Error(
            "AuthError.StoreNotFound", 
            "Store not found.");
        
        public static readonly Error MissingHeaders = new Error(
            "AuthError.MissingHeaders", 
            "Required headers: X-Store-Id, X-Machine-Name, X-API-Key.");
    }

    public async Task<Either<Subsystem, Error>> AuthenticateAsync(
        string storeId, 
        string machineName, 
        Guid apiKey)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            // Parse store ID (assuming ShortId is int)
            if (!int.TryParse(storeId, out var storeShortId))
                return AuthError.InvalidCredentials;

            // Find the store
            var store = await _context.Store
                .FirstOrDefaultAsync(s => s.ShortId == storeShortId);
            
            if (store is null)
                return AuthError.StoreNotFound;

            // Find the subsystem with matching credentials
            var subsystem = await _context.Subsystems
                .Include(s => s.Store)
                .FirstOrDefaultAsync(s =>
                    s.StoreId == store.ShortId &&
                    s.MachineName == machineName &&
                    s.APIKey == apiKey);

            if (subsystem is null)
                return AuthError.InvalidCredentials;

            // Check if subsystem is active
            if (!subsystem.IsActive)
                return AuthError.SubsystemInactive;

            return subsystem;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error during authentication for store: {StoreId}, machine: {MachineName}", 
                storeId, machineName);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error during authentication for store: {StoreId}, machine: {MachineName}", 
                storeId, machineName);
            return Error.UnknownError;
        }
    }

    public async Task<Either<Subsystem, Error>> AuthenticateFromHeadersAsync(HttpRequest request)
    {
        // Extract headers
        if (!request.Headers.TryGetValue("X-Store-Id", out var storeIdHeader) ||
            !request.Headers.TryGetValue("X-Machine-Name", out var machineNameHeader) ||
            !request.Headers.TryGetValue("X-API-Key", out var apiKeyHeader))
        {
            return AuthError.MissingHeaders;
        }

        var storeId = storeIdHeader.ToString();
        var machineName = machineNameHeader.ToString();
        
        if (!Guid.TryParse(apiKeyHeader.ToString(), out var apiKey))
            return AuthError.InvalidCredentials;

        return await AuthenticateAsync(storeId, machineName, apiKey);
    }

    public async Task<bool> IsAuthorizedAsync(string storeId, string machineName, Guid apiKey)
    {
        var result = await AuthenticateAsync(storeId, machineName, apiKey);
        return result.IsRight;
    }
}