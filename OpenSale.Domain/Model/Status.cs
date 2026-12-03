
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace OpenSale.Domain.Model;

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