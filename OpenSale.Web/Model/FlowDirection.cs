using System.ComponentModel;

namespace OpenSale.Web.Model;

public enum FlowDirection
{
    [Description("Entrada")]
    Inflow,
    [Description("Saída")]
    Outflow
}
