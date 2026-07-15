using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace OpenSale.Model.SaleUpload;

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

public class SaleHeaderUpload : BaseModel
{
    public int StoreId { get; set; }
    public int PosNumber { get; set; }
    public DateTime SaleDate { get; set; }
    public int SequentialNumber { get; set; }
    public SaleOperationType OperationType { get; set; }
    public string FiscalDocumentType { get; set; } = string.Empty;
    public SaleHeaderStatus SaleStatus { get; set; }
    public decimal GrossTotal { get; set; }
    public decimal DiscountTotal { get; set; }
    public decimal AdditionTotal { get; set; }
    public decimal NetTotal { get; set; }
    public int? ClientId { get; set; }
    public string CpfOnInvoice { get; set; } = string.Empty;
    public string OrderOrigin { get; set; } = string.Empty;
    public string Operator { get; set; } = string.Empty;
    public string Observation { get; set; } = string.Empty;
    public DateTime OpeningDateTime { get; set; }
    public DateTime? ClosingDateTime { get; set; }
}