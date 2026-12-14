
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;
using OpenSale.Domain.Model;

namespace OpenSale.ERP.Services.Seeding;

public static partial class SeedService
{
    public static async Task<List<ValidationResult>> SeedingBanks(IDbContextFactory<ApiContext> dbContextFactory)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();

        if (await db.Banks.AsNoTracking().AnyAsync())
        {
            Console.WriteLine("Banks table already populated. Skipping seed.");
            return [];
        }

        var path = Path.Combine(AppContext.BaseDirectory, "Seed", "Bancos.csv");
        if (!File.Exists(path))
            return [new ("CSV Bancos.csv não encontrado...")];

        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture) { HasHeaderRecord = true, Delimiter = ";" });

        var results = csv.GetRecords<Domain.CSV.Bank>()
            .Where(static e => !string.IsNullOrEmpty(e.Comp))
            .Select(static row =>
            {
                var name = row.Banco.Trim();
                return Bank.Create([], name.Length > 50 ? name[..50] : name, row.Comp);
            })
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

        var banks = results.Select(static result => result.Unwrap()).ToList();

        Console.WriteLine($"Inserting {banks.Count} Banks...");

        await db.Banks.AddRangeAsync(banks);
        await db.SaveChangesAsync();

        Console.WriteLine("Bank seed completed.");

        await transaction.CommitAsync();
        return [];
    }
}