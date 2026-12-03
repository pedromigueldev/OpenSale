using System.ComponentModel;

namespace OpenSale.Domain.Common;

public enum SaleHeaderStatus
{
    [Description("ABERTA")]
    OPEN,
    [Description("CANCELADA")]
    CANCELED,
    [Description("CONCLUIDA")]
    CLOSED
}
