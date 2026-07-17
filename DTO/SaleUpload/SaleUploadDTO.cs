using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components.Extensions;
using OpenSale.Context;

namespace OpenSale.DTO;

public class SaleUploadDTO : IValidatableObject
{
    [Required(ErrorMessage = "Cabeçalho da venda é obrigatório.")]
    public required SaleHeaderUploadDTO Header { get; set; }

    public List<SaleItemUploadDTO> Items { get; set; } = [];

    public SalePaymentUploadDTO? Payment { get; set; }

    public FiscalDataUploadDTO? FiscalData { get; set; } = new();

    public TefTransactionUploadDTO? TefTransaction { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var dbContext = validationContext.GetRequiredService<ApiContext>();
        if (dbContext is null)
        {
            yield return new ValidationResult($"Validation failed due to internal error.", []);
            yield break;
        }

        if (!dbContext.Store.Any(Header.StoreId.Equals))
        {
            yield return new ValidationResult($"StoreId não econtrada: {Header.StoreId}", [nameof(Header)]);
            yield break;
        }

        if (Payment != null && Header != null)
        {
            var expectedAmount = Header.NetTotal + Payment.Change;
            if (Math.Abs(Payment.AmountReceived - expectedAmount) > 0.01m)
            {
                yield return new ValidationResult(
                    $"Valor do pagamento ({Payment.AmountReceived:F2}) não confere com o total líquido da venda ({Header.NetTotal:F2}) + troco ({Payment.Change:F2}). Valor esperado: {expectedAmount:F2}.",
                    [nameof(Payment)]);
            }
        }

        if (Items != null && Items.Count != 0)
        {
            var productIds = Items
                .Where(i => i.ProductId.HasValue)
                .Select(i => i.ProductId!.Value)
                .Distinct()
                .ToList();

            var eans = Items
                .Where(i => !string.IsNullOrEmpty(i.Ean))
                .Select(i => i.Ean!)
                .Distinct()
                .ToList();

            if (productIds.Count == 0 && eans.Count == 0)
                yield break;

            var existingProducts = dbContext.Product
                .Where(p =>
                    (productIds.Count > 0 && productIds.Contains(p.ShortId)) ||
                    (eans.Count > 0 && p.EANs.Any(e => eans.Contains(e.EANString)))
                )
                .Select(p => new
                {
                    p.ShortId,
                    EANs = p.EANs.Select(e => e.EANString).ToList()
                })
                .ToList();

            var existingProductIds = existingProducts
                .Select(p => p.ShortId)
                .ToHashSet();

            var existingEans = existingProducts
                .SelectMany(p => p.EANs)
                .ToHashSet();

            if (productIds.Count > 0)
            {
                var missingProductIds = productIds
                    .Where(id => !existingProductIds.Contains(id))
                    .ToList();

                if (missingProductIds.Count != 0)
                {
                    var missingIds = string.Join(", ", missingProductIds);
                    yield return new ValidationResult(
                        $"Os seguintes ProductIds não foram encontrados no sistema: {missingIds}.",
                        [nameof(Items)]);
                    yield break;
                }
            }

            if (eans.Count > 0)
            {
                var missingEans = eans
                    .Where(ean => !existingEans.Contains(ean))
                    .ToList();

                if (missingEans.Count != 0)
                {
                    var missingEanList = string.Join(", ", missingEans);
                    yield return new ValidationResult(
                        $"Os seguintes EANs não foram encontrados no sistema: {missingEanList}.",
                        [nameof(Items)]);
                    yield break;
                }
            }
        }

        if (TefTransaction != null)
        {
            if (Header != null && Header.SaleStatus == SaleHeaderStatus.CLOSED)
            {
                if (TefTransaction.SaleHeaderId.HasValue && TefTransaction.SaleHeaderId != Header.Id)
                {
                    yield return new ValidationResult(
                        $"TEF {TefTransaction.TefSequential} está vinculado a outra venda.",
                        [$"TefTransactions[{TefTransaction}]"]);
                }
            }
        }
    }
}

public static class SaleUploadMapper
{
    extension(Model.SaleUpload.SaleUpload model)
    {
        public SaleUploadDTO ShallowModelToDTO()
        {
            if (model is null)
                return new SaleUploadDTO
                {
                    Header = new SaleHeaderUploadDTO()
                };

            return new SaleUploadDTO
            {
                Header = model.Header.ModelToDTO(),
                Items = [.. model.Items.Select(e => e.ModelToDTO())],
                Payment = model.Payment?.ModelToDTO(),
                FiscalData = model.FiscalData?.ModelToDTO(),
                TefTransaction = model.TefTransaction?.ModelToDTO()
            };
        }

        public SaleUploadDTO ModelToDTO()
        {
            if (model is null)
                return new SaleUploadDTO
                {
                    Header = new SaleHeaderUploadDTO()
                };

            return model.ShallowModelToDTO();
        }
    }

    extension(SaleUploadDTO saleUpload)
    {
        public Model.SaleUpload.SaleUpload DTOToModel()
        {
            return new()
            {
                Header = saleUpload.Header.DTOToModel(),
                Items = [.. saleUpload.Items.Select(e => e.DTOToModel())],
                Payment = saleUpload.Payment?.DTOToModel(),
                FiscalData = saleUpload.FiscalData?.DTOToModel(),
                TefTransaction = saleUpload.TefTransaction?.DTOToModel()
            };
        }

        public Either<ValidationResult, Model.SaleUpload.SaleUpload> ToDomain()
        {
            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(saleUpload);

            if (!Validator.TryValidateObject(saleUpload, context, validationResults, true))
            {
                var firstError = validationResults.First();

                return new ValidationResult(
                    firstError.MemberNames.FirstOrDefault() ?? "",
                    [firstError.ErrorMessage ?? ""]
                );
            }

            return saleUpload.DTOToModel();
        }
    }
}