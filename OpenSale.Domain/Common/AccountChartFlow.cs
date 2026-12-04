using System.ComponentModel;

namespace OpenSale.Domain.Common;

public enum AccountChartFlow
{
    [Description("Liquidação de Contas a Pagar")]
    AccountsPayableSettlement,
    [Description("Liquidação de Contas a Receber")]
    AccountsReceivableSettlement
}
