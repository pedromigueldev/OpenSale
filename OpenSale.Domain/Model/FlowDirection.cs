using System.ComponentModel;

namespace OpenSale.Domain.Model;

public enum FlowDirection
{
    [Description("Entrada")]
    Inflow,
    [Description("Saída")]
    Outflow
}
