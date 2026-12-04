using System.ComponentModel;

namespace OpenSale.Domain.Common;

public enum TefStatus
{
    [Description("Aberto")]
    Open,
    [Description("Em processamento")]
    Processing,
    [Description("Autorizado")]
    Authorized,
    [Description("Falha")]
    Failed,
    [Description("Negado")]
    Denied,
    [Description("Cancelado")]
    Cancelled,
    [Description("Estornado")]
    Reversed,
    [Description("Arquivado")]
    Archived,
    [Description("Cancelamento solicitado")]
    CancellationRequested
}
