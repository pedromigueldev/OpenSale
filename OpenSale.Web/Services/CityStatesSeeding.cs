using Microsoft.EntityFrameworkCore;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using System.Reflection;
using OpenSale.Web.Context;
using OpenSale.Web.Model;
using EFCore.BulkExtensions;
using Microsoft.AspNetCore.Identity;
using OpenSale.Web.DTO;
using ExcelDataReader;

namespace OpenSale.Web.Services;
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

    public static async Task InitializeBanksFromCsv(ApiContext db)
    {
        if (await db.Banks.AnyAsync())
        {
            Console.WriteLine("Banks table already populated. Skipping seed.");
            return;
        }

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            Delimiter = ";"
        };

        string path = Path.Combine(
            Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? "",
            @"Domain\Bancos.csv"
        );

        if (!File.Exists(path))
            throw new FileNotFoundException($"CSV file not found: {path}");

        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, config);

        var records = csv.GetRecords<Model.CSV.Bank>()
            .Select(row => new Model.Bank
            {
                Code = row.Comp,
                Name = row.Banco
            })
            .ToList();

        Console.WriteLine($"Inserting {records.Count} records...");

        await db.Banks.AddRangeAsync(records);
        await db.SaveChangesAsync();

        Console.WriteLine("State seed completed.");        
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
                Id = row.Code,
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
                Id = row.Code,
                Description = row.Description
            })
            .ToList();

        Console.WriteLine($"Inserting {records.Count} records...");

        await db.TableB.AddRangeAsync(records);
        await db.SaveChangesAsync();

        Console.WriteLine("TableB seed completed.");
    }

    private static async Task LoadTableBPisCofinsSeed (ApiContext db)
    {
        string path = Path.Combine(
            Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? "",
            @"Domain\TabelaBPisCofins.csv"
        );

        if (!File.Exists(path))
            throw new FileNotFoundException($"TabelaBPisCofins.csv file not found: {path}");

        using var reader = new StreamReader(path);

        var firstLine = await reader.ReadLineAsync() ?? "";
        
        reader.BaseStream.Position = 0;
        reader.DiscardBufferedData();
        var delimiter = firstLine.Contains(';') ? ";" : ",";
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            Delimiter = delimiter,
        };

        using var csv = new CsvReader(reader, config);

        var records = csv.GetRecords<Model.CSV.PisCofinsTable>()
            .Select(row => new Model.TabelaBPisCofins
            {
                Codigo = row.CST,
                Descricao = row.Descricao,
                Tipo = row.Tipo switch
                {
                    "Saída" => TabelaBPisCofinsTipo.Saida,
                    "Entrada" => TabelaBPisCofinsTipo.Entrada,
                    _ => throw new InvalidCastException("Value not possible")
                }
            })
            .ToList();

        Console.WriteLine($"Inserting {records.Count} records...");

        await db.TabelaBPisCofins.AddRangeAsync(records);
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

        if (await db.TabelaBPisCofins.AnyAsync())
            Console.WriteLine("TabelaBPisCofins already populated. Skipping seed.");
        else
            await LoadTableBPisCofinsSeed(db);
    }

    public static async Task InitializeDefaultUserAsync(IServiceProvider serviceProvider)
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<User>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        // Create Admin role if it doesn't exist
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            var role = new IdentityRole("Admin");
            await roleManager.CreateAsync(role);
            Console.WriteLine("Admin role created.");
        }

        if (!await roleManager.RoleExistsAsync("Vendedor"))
        {
            var role = new IdentityRole("Vendedor");
            await roleManager.CreateAsync(role);
            Console.WriteLine("Vendedor role created.");
        }

        if (!await roleManager.RoleExistsAsync("Gerente"))
        {
            var role = new IdentityRole("Gerente");
            await roleManager.CreateAsync(role);
            Console.WriteLine("Gerente role created.");
        }
        
        // Check if admin user already exists
        var existingUser = await userManager.FindByEmailAsync("stubsuporte@suporte.com");
        if (existingUser != null)
        {
            Console.WriteLine("Default admin user already exists. Skipping seed.");
            return;
        }


        // Create default user
        var user = new User
        {
            Email = "stubsuporte@suporte.com",
            UserName = "stubsuporte",
            EmailConfirmed = true,
            IsActive = true
        };

        var result = await userManager.CreateAsync(user, "sen.Stubsuporte.idk!0");

        if (result.Succeeded)
        {
            // Add user to Admin role
            await userManager.AddToRoleAsync(user, "Admin");
            Console.WriteLine("Default admin user created successfully.");
        }
        else
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            Console.WriteLine($"Error creating default admin user: {errors}");
        }
    }

    // using ExcelDataReader;
    // using System.Data;
    public static async Task InitializePaymentMethods(ApiContext db)
    {
        if (await db.PaymentType.AnyAsync())
        {
            Console.WriteLine("Payment methods already populated. Skipping seed.");
            return;
        }

        System.Text.Encoding.RegisterProvider(
            System.Text.CodePagesEncodingProvider.Instance);

        string path = Path.Combine(
            Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? "",
            @"Domain\MeiosPagamento.xlsx"
        );

        if (!File.Exists(path))
            throw new FileNotFoundException($"Xlsx file not found: {path}");

        using var stream = File.Open(path, FileMode.Open, FileAccess.Read);
        using var reader = ExcelReaderFactory.CreateReader(stream);
        var ds = reader.AsDataSet(new ExcelDataSetConfiguration
        {
            ConfigureDataTable = _ => new ExcelDataTableConfiguration
            {
                UseHeaderRow = false
            }
        });

        var table = ds.Tables[0];

        var records = new List<PaymentType>();

        // pula as duas primeiras linhas:
        // linha 0 -> "Tabela dos meios..."
        // linha 1 -> cabeçalho
        for (int i = 2; i < table.Rows.Count; i++)
        {
            var row = table.Rows[i];

            if (row.ItemArray.All(x => string.IsNullOrWhiteSpace(x?.ToString())))
                continue;

            if (!int.TryParse(row[0]?.ToString(), out var code))
                continue;

            records.Add(new PaymentType
            {
                Code = code,
                Description = row[1]?.ToString()?.Trim() ?? "",
            });
        }

        Console.WriteLine($"Inserting {records.Count} payment types...");

        await db.PaymentType.AddRangeAsync(records);
        await db.SaveChangesAsync();

        Console.WriteLine("Payment types seed completed.");
    }

    public static async Task InitializeCFOP(ApiContext db)
    {
        if (await db.Cfop.AnyAsync())
        {
            Console.WriteLine("CFOP already populated. Skipping seed.");
            return;
        }

        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

        string path = Path.Combine(
            Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? "",
            @"Domain\160314_Tabela_CFOP.xlsx"
        );

        if (!File.Exists(path))
            throw new FileNotFoundException($"Xlsx file not found: {path}");

        using var stream = File.Open(path, FileMode.Open, FileAccess.Read);
        using var reader = ExcelReaderFactory.CreateReader(stream);
        var ds = reader.AsDataSet(new ExcelDataSetConfiguration
        {
            ConfigureDataTable = _ => new ExcelDataTableConfiguration
            {
                UseHeaderRow = false
            }
        });

        var table = ds.Tables[0];

        var records = new List<Cfop>();

        // pula a primeira linhas:
        // linha 0 -> cabeçalho
        for (int i = 1; i < table.Rows.Count; i++)
        {
            var row = table.Rows[i];

            if (row.ItemArray.All(x => string.IsNullOrWhiteSpace(x?.ToString())))
                continue;

            var id = row[0]?.ToString()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(id))
                continue;


            records.Add(new Cfop
            {
                Id = id,
                Descricao = row[1]?.ToString()?.Trim() ?? "",
            });
        }

        var duplicateIds = records
            .GroupBy(x => x.Id, StringComparer.OrdinalIgnoreCase)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicateIds.Count > 0)
        {
            throw new InvalidOperationException(
                $"Duplicate CFOP IDs found: {string.Join(", ", duplicateIds)}"
            );
        }

        Console.WriteLine($"Inserting {records.Count} payment types...");

        await db.Cfop.AddRangeAsync(records);
        await db.SaveChangesAsync();

        Console.WriteLine("Payment types seed completed.");
    }
}