using System.ComponentModel;

namespace OpenSale.Domain.Common;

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
