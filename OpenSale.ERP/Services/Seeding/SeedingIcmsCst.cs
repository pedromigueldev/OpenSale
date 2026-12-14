
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;
using OpenSale.Domain.Model;

namespace OpenSale.ERP.Services.Seeding;

public static partial class SeedService
{
    public static async Task<List<ValidationResult>> SeedingIcmsCst(IDbContextFactory<ApiContext> dbContextFactory)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();

        if (await db.IcmsCsts.AsNoTracking().AnyAsync())
        {
            Console.WriteLine("tableB table already populated. Skipping seed.");
            return [];
        }

        var path = Path.Combine(AppContext.BaseDirectory, "Seed", "TableB.csv");
        if (!File.Exists(path))
            return [new ("CSV TableB.csv não encontrado...")];

        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture) { HasHeaderRecord = false, Delimiter = ";" });

        var results = csv.GetRecords<Domain.CSV.Table>()
            .Select(static row =>
            {
                return new IcmsCst(row.Code, row.Description);
            })
            .ToList();

        Console.WriteLine($"Inserting {results.Count}...");

        await db.IcmsCsts.AddRangeAsync(results);
        await db.SaveChangesAsync();

        Console.WriteLine("tableBs seed completed.");

        await transaction.CommitAsync();
        return [];
    }
}