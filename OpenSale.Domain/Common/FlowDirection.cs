using System.ComponentModel;

namespace OpenSale.Domain.Common;

public enum FlowDirection
{
    [Description("Entrada")]
    Inflow,
    [Description("Saída")]
    Outflow
}
