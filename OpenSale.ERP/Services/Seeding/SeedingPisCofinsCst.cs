using System.ComponentModel.DataAnnotations;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;
using OpenSale.Domain.Common;
using OpenSale.Domain.CSV;
using OpenSale.Domain.Model;

namespace OpenSale.ERP.Services.Seeding;

public static partial class SeedService
{
    public static async Task<List<ValidationResult>> SeedingPisCofinsCsts(IDbContextFactory<ApiContext> dbContextFactory)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();

        if (await db.PisCofinsCsts.AsNoTracking().AnyAsync())
        {
            Console.WriteLine("PisCofinsCsts table already populated. Skipping seed.");
            return [];
        }

        var path = Path.Combine(AppContext.BaseDirectory, "Seed", "TabelaBPisCofins.csv");
        if (!File.Exists(path))
            return [new ("CSV TabelaBPisCofins.csv não encontrado...")];

        var records = GetPisCofinsCstsFromPath(path);

        Console.WriteLine($"Inserting {records.Count} PisCofinsCsts...");

        await db.PisCofinsCsts.AddRangeAsync(records);
        await db.SaveChangesAsync();

        Console.WriteLine("PisCofinsCsts seed completed.");

        await transaction.CommitAsync();
        return [];
    }

    public static List<PisCofinsCst> GetPisCofinsCstsFromPath(string path)
    {
        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture) { Delimiter = ";" });

        return [.. csv.GetRecords<PisCofinsTable>()
            .Select(static row => new PisCofinsCst(
                row.CST.Trim(),
                row.Descricao.Trim(),
                row.Tipo.Trim() == "Entrada" ? PisCofinsCstType.Inbound : PisCofinsCstType.Outbound))];
    }
}
