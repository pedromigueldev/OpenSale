
using System.Globalization;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.Model.CSV;

namespace OpenSale.Services;

public sealed class NcmTaxMap : ClassMap<NcmTax>
{
    public NcmTaxMap()
    {
        Map(m => m.Codigo).Name("codigo");
        Map(m => m.Ex).Name("ex");
        Map(m => m.Tipo).Name("tipo");
        Map(m => m.Descricao).Name("descricao");
        Map(m => m.NacionalFederal)
            .Name("nacionalfederal")
            .TypeConverterOption.CultureInfo(CultureInfo.InvariantCulture);
        Map(m => m.ImportadosFederal)
            .Name("importadosfederal")
            .TypeConverterOption.CultureInfo(CultureInfo.InvariantCulture);
        Map(m => m.Estadual)
            .Name("estadual")
            .TypeConverterOption.CultureInfo(CultureInfo.InvariantCulture);
        Map(m => m.Municipal)
            .Name("municipal")
            .TypeConverterOption.CultureInfo(CultureInfo.InvariantCulture);
        Map(m => m.VigenciaInicio)
            .Name("vigenciainicio")
            .TypeConverterOption.Format("dd/MM/yyyy");
        Map(m => m.VigenciaFim)
            .Name("vigenciafim")
            .TypeConverterOption.Format("dd/MM/yyyy");
        Map(m => m.Chave).Name("chave");
        Map(m => m.Versao).Name("versao");
        Map(m => m.Fonte).Name("fonte");
    }
}


public class ProcessNCMsFileService(
    FileProcessingQueue Queue,
    ILogger<ProcessNCMsFileService> Logger,
    IServiceScopeFactory ScopeFactory) : BackgroundService
{
    public static bool IsVersionLower(string v1, string v2)
    {
        var p1 = v1.Split('.');
        var p2 = v2.Split('.');

        int length = Math.Max(p1.Length, p2.Length);

        for (int i = 0; i < length; i++)
        {
            var s1 = i < p1.Length ? p1[i] : "0";
            var s2 = i < p2.Length ? p2[i] : "0";

            bool n1 = int.TryParse(s1, out int i1);
            bool n2 = int.TryParse(s2, out int i2);

            if (n1 && n2)
            {
                if (i1 != i2)
                    return i1 < i2;
            }
            else
            {
                int cmp = string.Compare(s1, s2, StringComparison.OrdinalIgnoreCase);
                if (cmp != 0)
                    return cmp < 0;
            }
        }

        return false;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Logger.LogInformation("File Processing Service started");
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var request = await Queue.DequeueAsync(stoppingToken);
                if (request is not null) 
                    await ProcessFileAsync(request);
            }
            catch (OperationCanceledException)
            {
                // Service is stopping
                break;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error processing file");
            }
        }
        Logger.LogInformation("File Processing Service stopped");
    }

    private async Task ProcessFileAsync(FileProcessingRequest request)
    {
        Logger.LogInformation("Processing file: {FileName}", request.FileName);

        using var scope = ScopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApiContext>();

        try
        {
            var config = new CsvConfiguration(new CultureInfo("pt-BR"))
            {
                Delimiter = ";",
                PrepareHeaderForMatch = args => args.Header.ToLowerInvariant(),

            };


            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(request.FileContent));
            using var reader = new StreamReader(stream);
            using var csv = new CsvReader(reader, config);
            csv.Context.RegisterClassMap<NcmTaxMap>();

            var allRecords = csv.GetRecords<NcmTax>().ToList();
            var allNCMS = dbContext.NCM.ToList();
            var ncmDict = allNCMS
                                .GroupBy(x => x.NCMId)
                                .ToDictionary(g => g.Key, g => g.First());
            var recordsWithLowerVersion = allRecords.Any(r => ncmDict.TryGetValue(r.Codigo, out var db) && (IsVersionLower(r.Versao, db.Version) || r.Versao == db.Version));

            if (recordsWithLowerVersion)
            {
                request.ErrorMessage = "A versão enviada é menor ou igual à registrada no banco de dados";
                request.ProcessedFailed = true;
                await dbContext.SaveChangesAsync();
                Logger.LogInformation("Failed processing records due to version downgrade attempt.");
                return;
            }
                    
            var toUpdate = allRecords.Where(r => ncmDict.TryGetValue(r.Codigo, out var db) && IsVersionLower(db.Version, r.Versao));
            var toAdd = allRecords.Where(r => !ncmDict.ContainsKey(r.Codigo));
            var toRemove = dbContext.NCM
                .AsEnumerable()
                .GroupBy(x => x.NCMId)
                .Where(g => g.Count() > 1)
                .SelectMany(g =>
                {
                    var keep = g.Aggregate((max, current) =>
                        IsVersionLower(max.Version, current.Version) ? current : max
                    );

                    return g.Where(x => x != keep);
                })
                .ToList();

            var totalRecords = toAdd.Count() + toUpdate.Count();
            var recordsProcessed = 0;
            request.RecordsProcessed = 0;
            
            foreach (var row in toAdd)
            {
                var ncm = new Model.NCM
                {
                    NCMId = row.Codigo,
                    Exeption = int.TryParse(row.Ex, out var ex) ? ex : 0,
                    Type = int.TryParse(row.Tipo, out var type) ? type : 0,
                    Description = row.Descricao,
                    FederalTaxRate = row.NacionalFederal,
                    StateTaxRate = row.Estadual,
                    CityTaxRate = row.Municipal,
                    InitialTerm = row.VigenciaInicio,
                    EndTerm = row.VigenciaFim,
                    Serial = row.Chave,
                    Version = row.Versao,
                    Origin = row.Fonte
                };

                await dbContext.NCM.AddAsync(ncm);
                recordsProcessed++;

                if (recordsProcessed % 10 == 0)
                    request.RecordsProcessed = Convert.ToInt32((double)recordsProcessed / totalRecords * 100);

                if (recordsProcessed % 100 == 0)
                {
                    await dbContext.SaveChangesAsync();
                    Logger.LogInformation("Processed {Count} records so far...", recordsProcessed);
                }
            }

            foreach (var row in toUpdate)
            {
                var ncm = ncmDict[row.Codigo];

                ncm.Exeption = int.TryParse(row.Ex, out var ex) ? ex : ncm.Exeption;
                ncm.Type = int.TryParse(row.Tipo, out var type) ? type : ncm.Type;
                ncm.Description = row.Descricao;
                ncm.FederalTaxRate = row.NacionalFederal;
                ncm.StateTaxRate = row.Estadual;
                ncm.CityTaxRate = row.Municipal;
                ncm.InitialTerm = row.VigenciaInicio;
                ncm.EndTerm = row.VigenciaFim;
                ncm.Serial = row.Chave;
                ncm.Version = row.Versao;
                ncm.Origin = row.Fonte;

                recordsProcessed++;

                if (recordsProcessed % 10 == 0)
                    request.RecordsProcessed =
                        Convert.ToInt32((double)recordsProcessed / totalRecords * 100);

                if (recordsProcessed % 100 == 0)
                {
                    await dbContext.SaveChangesAsync();
                    Logger.LogInformation("Processed {Count} records so far...", recordsProcessed);
                }
            }

            request.RecordsProcessed = 100;
            request.AddedField = toAdd.Count();
            request.UpdatedFields = totalRecords - request.AddedField;
            request.RemovedFields = toRemove.Count;
            
            request.ProcessFinished = true;
            await dbContext.SaveChangesAsync();
            Logger.LogInformation("Completed processing {FileName}: {Count} records", request.FileName, recordsProcessed);
        } 
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to process file: {FileName}", request.FileName);
            throw;
        }

    }
}