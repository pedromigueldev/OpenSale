
using System.Globalization;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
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
            var allRecords = csv.GetRecords<NcmTax>().ToList();
            var totalRecords = allRecords.Count;
            var recordsProcessed = 0;
            request.RecordsProcessed = 0;

            csv.Context.RegisterClassMap<NcmTaxMap>();
            
            foreach (var row in allRecords)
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
            
            request.RecordsProcessed = 100;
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