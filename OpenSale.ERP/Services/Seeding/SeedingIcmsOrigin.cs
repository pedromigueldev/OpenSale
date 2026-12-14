
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;
using OpenSale.Domain.Model;

namespace OpenSale.ERP.Services.Seeding;

public static partial class SeedService
{
    public static async Task<List<ValidationResult>> SeedingIcmsOrigin(IDbContextFactory<ApiContext> dbContextFactory)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();

        if (await db.IcmsOrigins.AsNoTracking().AnyAsync())
        {
            Console.WriteLine("tableA table already populated. Skipping seed.");
            return [];
        }

        var path = Path.Combine(AppContext.BaseDirectory, "Seed", "TableA.csv");
        if (!File.Exists(path))
            return [new ("CSV TableA.csv não encontrado...")];

        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture) { HasHeaderRecord = false, Delimiter = "," });

        var results = csv.GetRecords<Domain.CSV.Table>()
            .Select(static row =>
            {
                return new IcmsOrigin(row.Code, row.Description);
            })
            .ToList();

        Console.WriteLine($"Inserting {results.Count}...");

        await db.IcmsOrigins.AddRangeAsync(results);
        await db.SaveChangesAsync();

        Console.WriteLine("tableAs seed completed.");

        await transaction.CommitAsync();
        return [];
    }
}