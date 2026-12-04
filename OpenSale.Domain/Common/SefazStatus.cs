using System.ComponentModel;

namespace OpenSale.Domain.Common;

public enum SefazStatus
{
    [Description("Autorizado")]
    Authorized,
    [Description("Rejeitado")]
    Rejected,
    [Description("Denegado")]
    Denied,
    [Description("Cancelado")]
    Cancelled,
    [Description("Em processamento")]
    Processing,
    [Description("Pendente")]
    Pending
}
