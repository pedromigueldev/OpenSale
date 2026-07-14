using System.ComponentModel.DataAnnotations;

namespace OpenSale.DTO;

public class SaleUploadDTO : BaseDTO, IValidatableObject
{
    [Required(ErrorMessage = "Cabeçalho da venda é obrigatório.")]
    public required SaleHeaderUploadDTO Header { get; set; }

    [Required(ErrorMessage = "Itens da venda são obrigatórios.")]
    [MinLength(1, ErrorMessage = "Pelo menos um item deve ser informado.")]
    public required List<SaleItemUploadDTO> Items { get; set; }

    public List<SalePaymentUploadDTO> Payments { get; set; } = [];

    public FiscalDataUploadDTO FiscalData { get; set; } = new();

    public List<TefTransactionUploadDTO> TefTransactions { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Se a venda está concluída, deve ter pagamentos
        if (Header != null && Header.SaleStatus == SaleHeaderStatus.CLOSED)
        {
            if (Payments == null || Payments.Count == 0)
            {
                yield return new ValidationResult(
                    "Venda concluída deve ter pelo menos uma forma de pagamento.",
                    [nameof(Payments)]);
            }
        }

        // Validar soma dos pagamentos
        if (Payments != null && Payments.Count != 0 && Header != null)
        {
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