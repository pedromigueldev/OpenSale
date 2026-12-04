using System.ComponentModel;

namespace OpenSale.Domain.Common;

public enum AccountChartRegisterType
{
    [Description("Receita")]
    Revenue,
    [Description("Custo")]
    Cost,
    [Description("Despesa")]
    Expense,
}
