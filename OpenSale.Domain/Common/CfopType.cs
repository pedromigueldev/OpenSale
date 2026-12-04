using System.ComponentModel;

namespace OpenSale.Domain.Common;

public enum CfopType
{
    [Description("Entrada")]
    Entrada,
    [Description("Saída")]
    Saida,
    [Description("Desconhecido")]
    Desconhecido
}
