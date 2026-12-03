using System.ComponentModel;

namespace OpenSale.Domain.Common;

public enum TefTransactionType
{
    [Description("Venda")]
    Sale,
    [Description("Cancelamento")]
    Cancellation,
    [Description("Estorno")]
    Reversal
}
