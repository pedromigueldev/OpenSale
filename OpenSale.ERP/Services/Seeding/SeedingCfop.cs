
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;
using OpenSale.Domain.Model;
using ExcelDataReader;

namespace OpenSale.ERP.Services.Seeding;

public static partial class SeedService
{
    public static async Task<List<ValidationResult>> SeedingCfops(IDbContextFactory<ApiContext> dbContextFactory)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();

        if (await db.Cfops.AsNoTracking().AnyAsync())
        {
            Console.WriteLine("Banks table already populated. Skipping seed.");
            return [];
        }

        var path = Path.Combine(AppContext.BaseDirectory, "Seed", "160314_Tabela_CFOP.xlsx");
        if (!File.Exists(path))
            return [new ("CSV Bancos.csv não encontrado...")];

        var records = GetCfopsFromPath(path);

        Console.WriteLine($"Inserting {records} cfops...");

        await db.Cfops.AddRangeAsync(records);
        await db.SaveChangesAsync();

        Console.WriteLine("Cfops seed completed.");

        await transaction.CommitAsync();
        return [];
    }

    public static List<Cfop> GetCfopsFromPath(string path) {
        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

        using var stream = File.Open(path, FileMode.Open, FileAccess.Read);
        using var reader = ExcelReaderFactory.CreateReader(stream);

        var ds = reader.AsDataSet(new ExcelDataSetConfiguration
        {
            ConfigureDataTable = static _ => new ExcelDataTableConfiguration
            {
                UseHeaderRow = false
            }
        });

        var table = ds.Tables[0];
        var records = new List<Cfop>();

        for (int i = 1; i < table.Rows.Count; i++)
        {
            var row = table.Rows[i];

            if (row.ItemArray.All(static x => string.IsNullOrWhiteSpace(x?.ToString())))
                continue;

            var id = row[0]?.ToString()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(id))
                continue;


            records.Add(new Cfop
            {
                Id = id,
                Description = row[1]?.ToString()?.Trim() ?? "",
            });
        }

        return records;
    }
}