
using System.Diagnostics;
using System.Globalization;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Components.Pages.NCM.Data;
using OpenSale.Web.Context;
using OpenSale.Web.Model.CSV;

namespace OpenSale.Web.Services;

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

public class ProcessNCMsFileService(FileProcessingQueue Queue, ILogger<ProcessNCMsFileService> Logger, IServiceScopeFactory ScopeFactory) : BackgroundService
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
                PrepareHeaderForMatch = args => args.Header.ToLowerInvariant()
            };

            using var reader = new StringReader(request.FileContent);
            using var csv = new CsvReader(reader, config);

            csv.Context.RegisterClassMap<NcmTaxMap>();

            var records = csv.GetRecords<NcmTax>().Where(e => e.Codigo.Length == 8).ToList();

            var existingNcms = await dbContext.NCM
                .Where(x => x.NCMId.Length == 8)
                .ToListAsync();

            var ncmByCode = existingNcms
                .GroupBy(x => x.NCMId)
                .ToDictionary(x => x.Key, x => x.First());

            if (records.Any(x =>
                    ncmByCode.TryGetValue(x.Codigo, out var existing) &&
                    !IsVersionLower(existing.Version, x.Versao)))
            {
                Queue.ErrorMessage =
                    "A versão enviada é menor ou igual à registrada no banco de dados";

                Queue.ProcessedFailed = true;

                Logger.LogInformation(
                    "Failed processing records due to version downgrade attempt.");

                return;
            }

            var newNcms = records
                .Where(x => !ncmByCode.ContainsKey(x.Codigo))
                .Select(MapToNcm)
                .ToList();

            records
                .Where(x =>
                    ncmByCode.TryGetValue(x.Codigo, out var existing) &&
                    IsVersionLower(existing.Version, x.Versao))
                .ToList()
                .ForEach(x => UpdateNcm(ncmByCode[x.Codigo], x));

            var duplicatedNcms = existingNcms
                .GroupBy(x => x.NCMId)
                .Where(x => x.Count() > 1)
                .SelectMany(x =>
                {
                    var keep = x.MaxBy(ncm => ncm.Version);
                    return x.Where(ncm => ncm != keep);
                })
                .ToList();

            Queue.RecordsProcessed = 0;

            dbContext.NCM.AddRange(newNcms);

            using var progressCts = new CancellationTokenSource();
            var progressTask = SimulateProgressAsync(newNcms.Count, progressCts.Token);

            await dbContext.SaveChangesAsync();
            progressCts.Cancel();

            await progressTask;

            Queue.RecordsProcessed = 100;

            if (duplicatedNcms.Count > 0)
            {
                await dbContext.BulkDeleteAsync(
                    duplicatedNcms,
                    new BulkConfig { BatchSize = 1000 });
            }

            Queue.RecordsProcessed = 100;
            Queue.AddedField = newNcms.Count;
            Queue.UpdatedFields = records.Count(x =>
                ncmByCode.TryGetValue(x.Codigo, out var existing) &&
                IsVersionLower(existing.Version, x.Versao));

            Queue.RemovedFields = duplicatedNcms.Count;
            Queue.ProcessFinished = true;

            Logger.LogInformation(
                "Completed processing {FileName}: {Count} records",
                request.FileName,
                newNcms.Count);
        }
        catch (Exception ex)
        {
            Queue.ProcessedFailed = true;
            Queue.ErrorMessage = ex.Message;

            Logger.LogError(
                ex,
                "Failed to process file: {FileName}",
                request.FileName);

            throw;
        }

        static NCM MapToNcm(NcmTax row) => new()
        {
            NCMId = row.Codigo,
            Exeption = int.TryParse(row.Ex, out var ex) ? ex : 0,
            Type = int.TryParse(row.Tipo, out var type) ? type : 0,
            Description = row.Descricao.ToUpperInvariant(),
            FederalTaxRate = row.NacionalFederal,
            StateTaxRate = row.Estadual,
            CityTaxRate = row.Municipal,
            InitialTerm = row.VigenciaInicio,
            EndTerm = row.VigenciaFim,
            Serial = row.Chave,
            Version = row.Versao,
            Origin = row.Fonte
        };

        static NCM UpdateNcm(NCM ncm, NcmTax row)
        {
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

            return ncm;
        }
    }

    private async Task SimulateProgressAsync(int total, CancellationToken cancellationToken)
    {
        if (total <= 0)
        {
            Queue.RecordsProcessed = 99;
            return;
        }

        var duration = Math.Clamp(total / 800.0, 2, 30);
        var progress = 0.0;
        var stopwatch = Stopwatch.StartNew();

        try
        {
            while (progress < 99)
            {
                var elapsed = stopwatch.Elapsed.TotalSeconds;
                var time = Math.Min(elapsed / duration, 1);

                progress = 99 * (1 - Math.Pow(1 - time, 3));

                Queue.RecordsProcessed = Math.Min(99, (int)progress);

                if (progress >= 98.9)
                    break;

                await Task.Delay(150, cancellationToken);
            }
        }
        catch {}
    }
}