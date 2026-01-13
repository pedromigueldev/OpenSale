using Microsoft.EntityFrameworkCore;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using System.Reflection;
using OpenSale.Context;
using EFCore.BulkExtensions;

namespace OpenSale.Services;

public class Seed
{
    public static async Task InitializeCityFromCsvAsync(ApiContext db)
    {
        if (await db.City.AnyAsync())
        {
            Console.WriteLine("City table already populated. Skipping seed.");
            return;
        }

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = false
        };

        string path = Path.Combine(
            Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? "",
            @"Domain\city.csv"
        );

        if (!File.Exists(path))
            throw new FileNotFoundException($"CSV file not found: {path}");

        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, config);

        var states = db.State.ToDictionary(s => s.FederalUnityCode, s => s);
        var records = csv.GetRecords<Model.CSV.City>()
            .Select(row => new Model.City
            {
                CityCode = row.CityCode,
                CityName = row.CityName,
                UnityName = row.UnityName,
                FederalUnityCode = row.FederalUnityCode
            })
            .ToList();

        Console.WriteLine($"Inserting {records.Count} records...");

        records.ForEach(c =>
        {
            var state = states.GetValueOrDefault(c.FederalUnityCode);
            if (state is not null)
            {
                c.State = state;
            }
        });

        await db.City.AddRangeAsync(records);
        await db.SaveChangesAsync();

        Console.WriteLine("City seed completed.");
    }

    public static async Task InitializeStateFromCsvAsync(ApiContext db)
    {
        if (await db.State.AnyAsync())
        {
            Console.WriteLine("State table already populated. Skipping seed.");
            return;
        }

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = false
        };

        string path = Path.Combine(
            Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? "",
            @"Domain\state.csv"
        );

        if (!File.Exists(path))
            throw new FileNotFoundException($"CSV file not found: {path}");

        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, config);

        var records = csv.GetRecords<Model.CSV.State>()
            .Select(row => new Model.State
            {
                UnityShortName = row.UnityShortName,
                UnityName = row.UnityName,
                FederalUnityCode = row.FederalUnityCode,
                Cities = new List<Model.City>()
            })
            .ToList();

        Console.WriteLine($"Inserting {records.Count} records...");

        await db.State.AddRangeAsync(records);
        await db.SaveChangesAsync();

        Console.WriteLine("State seed completed.");
    }

    private static async Task LoadTableASeed (ApiContext db)
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = false
        };

        string path = Path.Combine(
            Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? "",
            @"Domain\TableA.csv"
        );

        if (!File.Exists(path))
            throw new FileNotFoundException($"TableA.csv file not found: {path}");

        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, config);

        var records = csv.GetRecords<Model.CSV.Table>()
            .Select(row => new Model.TableA
            {
                Code = int.TryParse(row.Code, out int value) ? value : throw new InvalidCastException(),
                Description = row.Description
            })
            .ToList();

        Console.WriteLine($"Inserting {records.Count} records...");

        await db.TableA.AddRangeAsync(records);
        await db.SaveChangesAsync();

        Console.WriteLine("TableA seed completed.");
    }

    private static async Task LoadTableBSeed (ApiContext db)
    {
        string path = Path.Combine(
            Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? "",
            @"Domain\TableB.csv"
        );

        if (!File.Exists(path))
            throw new FileNotFoundException($"TableB.csv file not found: {path}");

        using var reader = new StreamReader(path);

        var firstLine = await reader.ReadLineAsync() ?? "";
        
        reader.BaseStream.Position = 0;
        reader.DiscardBufferedData();
        var delimiter = firstLine.Contains(';') ? ";" : ",";
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = false,
            Delimiter = delimiter,
        };

        using var csv = new CsvReader(reader, config);

        var records = csv.GetRecords<Model.CSV.Table>()
            .Select(row => new Model.TableB
            {
                Code = int.TryParse(row.Code, out int value) ? value : throw new InvalidCastException(),
                Description = row.Description
            })
            .ToList();

        Console.WriteLine($"Inserting {records.Count} records...");

        await db.TableB.AddRangeAsync(records);
        await db.SaveChangesAsync();

        Console.WriteLine("TableB seed completed.");
    }

    internal static async Task InitializeTablesFromCsvAsync(ApiContext db)
    {
        if (await db.TableA.AnyAsync())
            Console.WriteLine("TableA already populated. Skipping seed.");
        else
            await LoadTableASeed(db);
        
        if (await db.TableB.AnyAsync())
            Console.WriteLine("TableB already populated. Skipping seed.");
        else
            await LoadTableBSeed(db);
    }
}