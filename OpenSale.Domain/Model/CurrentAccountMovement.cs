using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Common;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record CurrentAccountMovement(
    [property: Key]
    int CurrentAccountMovementId,

    [Range(1, int.MaxValue, ErrorMessage = "Conta corrente é obrigatória.")]
    int CurrentAccountId,

    decimal Amount,

    [EnumDataType(typeof(AccountChartDirection))]
    AccountChartDirection MovementType,

    AccountChartFlow? PaymentReason,

    DateTime Date,

    string Description,

    string? CreatedByUser
) : BaseModel;
