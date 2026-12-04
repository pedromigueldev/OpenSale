using System.ComponentModel;

namespace OpenSale.Domain.Common;

public enum TaxIndicator
{
    [Description("Tributação Regular")]
    TRIBUTACAO_REGULAR,
    [Description("Crédito Presumido")]
    CREDITO_PRESUMIDO,
    [Description("Estorno de Crédito")]
    ESTORNO_DE_CREDITO
}
