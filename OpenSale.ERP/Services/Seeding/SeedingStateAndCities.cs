using System.ComponentModel.DataAnnotations;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;
using OpenSale.Domain.Model;
using SmartCtor.Monadics;

namespace OpenSale.ERP.Services.Seeding;

public static partial class SeedService
{
    public static async Task<bool> SeedingStateAndCities(IDbContextFactory<ApiContext> dbContextFactory)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();

        if (await StateSeedingService(db) is List<ValidationResult> statesResults)
        {
            await transaction.RollbackAsync();
            statesResults.ForEach(Console.WriteLine);
            return false;
        }
        if (await CitySeedingService(db) is List<ValidationResult> cityResults)
        {
            await transaction.RollbackAsync();
            cityResults.ForEach(Console.WriteLine);
            return false;
        }

        await transaction.CommitAsync();
        return true;
    }

    public static async Task<Result<List<City>, List<ValidationResult>>> CitySeedingService(ApiContext db)
    {
        if (await db.Cities.AsNoTracking().AnyAsync())
        {
            Console.WriteLine("City table already populated. Skipping seed.");
            return new List<City>();
        }

        var path = Path.Combine(AppContext.BaseDirectory, "Seed", "city.csv");
        if (!File.Exists(path))
            return new List<ValidationResult> { new($"CSV file not found: {path}") };

        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture) { HasHeaderRecord = false });

        var results = csv.GetRecords<Domain.CSV.City>()
            .Select(static row =>
                // The CSV code is only unique within a state: UF + code = 7-digit IBGE code (e.g. 11 + 00015 = 1100015).
                CityId.Create(row.FederalUnityCode * 100000 + row.CityCode).AndThen(cityCode =>
                StateId.Create(row.FederalUnityCode).AndThen(stateCode =>
                City.Create(
                    CityCode: cityCode,
                    FederalUnityCode: stateCode,
                    UnityName: row.UnityName,
                    CityName: row.CityName,
                    State: default!))))
            .ToList();

        var errors = results
            .SelectMany(static result => result switch
            {
                List<ValidationResult> e => e,
                _ => []
            })
            .ToList();

        if (errors.Count > 0)
            return errors;

        var cities = results.Select(static result => result.Unwrap()).ToList();

        Console.WriteLine($"Inserting {cities.Count} cities...");

        await db.Cities.AddRangeAsync(cities);
        await db.SaveChangesAsync();

        Console.WriteLine("City seed completed.");
        return cities;
    }

    public static async Task<Result<List<State>, List<ValidationResult>>> StateSeedingService(ApiContext db)
    {
        if (await db.States.AsNoTracking().AnyAsync())
        {
            Console.WriteLine("State table already populated. Skipping seed.");
            return new List<State>();
        }

        var path = Path.Combine(AppContext.BaseDirectory, "Seed", "state.csv");
        if (!File.Exists(path))
            return new List<ValidationResult> { new($"CSV file not found: {path}") };

        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture) { HasHeaderRecord = false });

        var results = csv.GetRecords<Domain.CSV.State>()
            .Select(static row => StateId.Create(row.FederalUnityCode).AndThen(stateCode =>
                State.Create(
                    FederalUnityCode: stateCode,
                    UnityName: row.UnityName,
                    UnityShortName: row.UnityShortName)))
            .ToList();

        var errors = results
            .SelectMany(static result => result switch
            {
                List<ValidationResult> e => e,
                _ => []
            })
            .ToList();

        if (errors.Count > 0)
            return errors;

        var states = results.Select(static result => result.Unwrap()).ToList();

        Console.WriteLine($"Inserting {states.Count} states...");

        await db.States.AddRangeAsync(states);
        await db.SaveChangesAsync();

        Console.WriteLine("State seed completed.");
        return states;
    }
}
