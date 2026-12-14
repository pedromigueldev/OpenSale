using System.ComponentModel;

namespace OpenSale.Domain.Common;

public enum CfopType
{
    [Description("Entrada")]
    Inbound,
    [Description("Saída")]
    Outbound,
    [Description("Desconhecido")]
    Unknown
}
