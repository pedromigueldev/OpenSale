using System.ComponentModel.DataAnnotations;
using Microsoft.FluentUI.AspNetCore.Components.Extensions;
using OpenSale.Context;

namespace OpenSale.DTO;

public class SaleUploadDTO : BaseDTO, IValidatableObject
{
    [Required(ErrorMessage = "Cabeçalho da venda é obrigatório.")]
    public required SaleHeaderUploadDTO Header { get; set; }

    public List<SaleItemUploadDTO> Items { get; set; } = [];

    public List<SalePaymentUploadDTO> Payments { get; set; } = [];

    public FiscalDataUploadDTO FiscalData { get; set; } = new();

    public List<TefTransactionUploadDTO> TefTransactions { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var dbContext = validationContext.GetRequiredService<ApiContext>();
        if (dbContext is null)
        {
            yield return new ValidationResult($"Validation failed due to internal error.", []);
            yield break;
        }

        if (Payments != null && Payments.Count != 0 && Header != null)
        {
            foreach (var paym in Payments)
            {
                var option = paym.FindPaymentOption(dbContext);
                if (option is not null)
                {
                    if (Header.OperationType == SaleOperationType.Receive && !option.EnableReceiving)
                    {
                        yield return new ValidationResult(
                            $"Header está como {Header.OperationType.GetDescription()} mas está desabilitado para recebimento",
                            [nameof(Header)]);
                    }

                    if (Header.OperationType == SaleOperationType.Payment && !option.EnablePayment)
                    {
                        yield return new ValidationResult(
                            $"Header está como {Header.OperationType.GetDescription()} mas está desabilitado para pagamento",
                            [nameof(Header)]);
                    }
                }

            }

            var totalPayments = Payments.Sum(p => p.AmountReceived);
            if (Math.Abs(totalPayments - Header.NetTotal) > 0.01m)
            {
                yield return new ValidationResult(
                    $"Soma dos pagamentos ({totalPayments:F2}) não confere com o total líquido da venda ({Header.NetTotal:F2}).",
                    [nameof(Payments)]);
            }
        }

        if (TefTransactions != null && TefTransactions.Count != 0)
        {
            if (Header != null && Header.SaleStatus == SaleHeaderStatus.CLOSED)
            {
                foreach (var tef in TefTransactions)
                {
                    // Se TEF tem SaleHeaderId, deve corresponder ao header atual
                    if (tef.SaleHeaderId.HasValue && tef.SaleHeaderId != Header.Id)
                    {
                        yield return new ValidationResult(
                            $"TEF {tef.TefSequential} está vinculado a outra venda.",
                            [$"TefTransactions[{TefTransactions.IndexOf(tef)}]"]);
                    }
                }
            }
        }
    }
}