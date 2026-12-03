using System.ComponentModel;

namespace OpenSale.Domain.Common;

public enum AccountChartDirection
{
    [Description("Entrada")]
    Inflow,
    [Description("Saída")]
    Outflow
}
