using System.ComponentModel.DataAnnotations;
using Microsoft.FluentUI.AspNetCore.Components.Extensions;
using OpenSale.Context;

namespace OpenSale.DTO;

public class SaleUploadDTO : BaseDTO, IValidatableObject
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

        if (Payment != null && Header != null)
        {
            if (Math.Abs(Payment.AmountReceived - Header.NetTotal) > 0.01m)
            {
                yield return new ValidationResult(
                    $"Soma dos pagamentos ({Payment.AmountReceived:F2}) não confere com o total líquido da venda ({Header.NetTotal:F2}).",
                    [nameof(Payment)]);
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

public static class SaleUploadExt {
    extension (Model.SaleUpload.SaleUpload saleUpload)
    {
        
    }
}