using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace OpenSale.DTO;

public enum SaleHeaderStatus
{
    [Description("ABERTA")]
    OPEN,
    [Description("CANCELADA")]
    CANCELED,
    [Description("CONCLUIDA")]
    CLOSED
}

public enum SaleOperationType
{
    [Description("Venda")]
    Sale = 1,

    [Description("Cancelamento")]
    Cancellation = 2,

    [Description("Sangria")]
    CashRemoval = 3,

    [Description("Reforço de Caixa")]
    CashSupply = 4,

    [Description("Abertura de Caixa")]
    CashRegisterOpening = 5,

    [Description("Fechamento de Caixa")]
    CashRegisterClosing = 6,

    [Description("Saída de Operador")]
    OperatorLogout = 7,

    [Description("Entrada de Operador")]
    OperatorLogin = 8,

    [Description("Empréstimo")]
    Loan = 9,

    [Description("Recebimento de Conta a Receber")]
    AccountsReceivableReceipt = 10
}

public class SaleHeaderUploadDTO : BaseDTO, IValidatableObject
{
    [Required(ErrorMessage = "ID da loja é obrigatório.")]
    public int StoreId { get; set; }

    [Required(ErrorMessage = "Número do PDV é obrigatório.")]
    public int PosNumber { get; set; }

    [Required(ErrorMessage = "Data da venda é obrigatória.")]
    public DateTime SaleDate { get; set; }

    [Required(ErrorMessage = "Número sequencial é obrigatório.")]
    public int SequentialNumber { get; set; }

    [Required(ErrorMessage = "Tipo de operação é obrigatório.")]
    public SaleOperationType OperationType { get; set; }

    [Required(ErrorMessage = "Tipo de documento fiscal é obrigatório.")]
    [StringLength(20, ErrorMessage = "Tipo de documento fiscal deve ter no máximo 20 caracteres.")]
    public string FiscalDocumentType { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Situação da venda é obrigatória.")]
    public SaleHeaderStatus SaleStatus { get; set; }
    
    [Required(ErrorMessage = "Total bruto é obrigatório.")]
    [Range(0, double.MaxValue, ErrorMessage = "Total bruto deve ser maior ou igual a zero.")]
    public decimal GrossTotal { get; set; }

    [Required(ErrorMessage = "Total de descontos é obrigatório.")]
    [Range(0, double.MaxValue, ErrorMessage = "Total de descontos deve ser maior ou igual a zero.")]
    public decimal DiscountTotal { get; set; }

    [Required(ErrorMessage = "Total de acréscimos é obrigatório.")]
    [Range(0, double.MaxValue, ErrorMessage = "Total de acréscimos deve ser maior ou igual a zero.")]
    public decimal AdditionTotal { get; set; }

    [Required(ErrorMessage = "Total líquido é obrigatório.")]
    [Range(0, double.MaxValue, ErrorMessage = "Total líquido deve ser maior ou igual a zero.")]
    public decimal NetTotal { get; set; }

    public int? ClientId { get; set; }
    
    [StringLength(14, ErrorMessage = "CPF deve ter 11 ou 14 caracteres.")]
    public string CpfOnInvoice { get; set; } = string.Empty;
    
    [StringLength(50, ErrorMessage = "Pedido de origem deve ter no máximo 50 caracteres.")]
    public string OrderOrigin { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Operador deve ter no máximo 50 caracteres.")]
    public string Operator { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Observação deve ter no máximo 1000 caracteres.")]
    public string Observation { get; set; } = string.Empty;

    [Required(ErrorMessage = "Data/hora de abertura é obrigatória.")]
    public DateTime OpeningDateTime { get; set; }

    public DateTime? ClosingDateTime { get; set; }

    private bool IsValidTotals() => NetTotal == GrossTotal - DiscountTotal + AdditionTotal;

    private bool IsValidTimeline()
    {
        if (SaleStatus == SaleHeaderStatus.CLOSED && !ClosingDateTime.HasValue)
            return false;

        if (ClosingDateTime.HasValue && ClosingDateTime.Value < OpeningDateTime)
            return false;

        return true;
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrEmpty(Operator) && Operator.Length > 50)
        {
            yield return new ValidationResult(
                "Operador deve ter no máximo 50 caracteres.",
                [nameof(Operator)]);
        }

        if (!string.IsNullOrEmpty(Observation) && Observation.Length > 1000)
        {
            yield return new ValidationResult(
                "Observação deve ter no máximo 1000 caracteres.",
                [nameof(Observation)]);
        }

        if (!IsValidTotals())
        {
            yield return new ValidationResult(
                "Total líquido inválido. Deve ser igual a Bruto - Descontos + Acréscimos.",
                [nameof(NetTotal)]);
        }

        if (!IsValidTimeline())
        {
            if (SaleStatus == SaleHeaderStatus.CLOSED && !ClosingDateTime.HasValue)
            {
                yield return new ValidationResult(
                    "Data/hora de fechamento é obrigatória quando a venda está concluída.",
                    [nameof(ClosingDateTime)]);
            }
            else if (ClosingDateTime.HasValue && ClosingDateTime.Value < OpeningDateTime)
            {
                yield return new ValidationResult(
                    "Data/hora de fechamento deve ser posterior à data/hora de abertura.",
                    [nameof(ClosingDateTime)]);
            }
            else
            {
                yield return new ValidationResult(
                    "Linha do tempo inválida. Verifique as datas/horas de abertura e fechamento.",
                    [nameof(OpeningDateTime), nameof(ClosingDateTime)]);
            }
        }

        if (!string.IsNullOrEmpty(CpfOnInvoice))
        {
            var cpf = CpfOnInvoice.Replace(".", "").Replace("-", "").Replace("/", "");
            if (cpf.Length != 11 && cpf.Length != 14)
            {
                yield return new ValidationResult(
                    "CPF deve ter 11 dígitos (sem máscara) ou 14 dígitos (com máscara).",
                    [nameof(CpfOnInvoice)]);
            }
        }

        // Cancelamento deve ter status CANCELED
        if (OperationType == SaleOperationType.Cancellation && SaleStatus != SaleHeaderStatus.CANCELED)
        {
            yield return new ValidationResult(
                "Vendas com tipo de operação 'Cancelamento' devem ter status 'CANCELADA'.",
                [nameof(SaleStatus)]);
        }
    }
}