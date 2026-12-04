using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace OpenSale.Domain.Common;

public enum Status
{
    [Description("Ativo")]
    ACTIVE,
    [Description("Excluído")]
    DELETED,
    [Description("Inativo")]
    INACTIVE,
    [Description("Pendente")]
    PENDING,
    [Description("Estornado")]
    REVERTED
}
