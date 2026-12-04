using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Common;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record CurrentAccountMovementDto(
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
);

public static partial class ModelMapper
{
    public static Result<CurrentAccountMovement, List<ValidationResult>> ToDomain(this CurrentAccountMovementDto self)
    {
        return CurrentAccountMovement.Create(
            self.CurrentAccountMovementId,
            self.CurrentAccountId,
            self.Amount,
            self.MovementType,
            self.PaymentReason,
            self.Date,
            self.Description,
            self.CreatedByUser);
    }

    public static CurrentAccountMovementDto ToDto(this CurrentAccountMovement self) => new(
        self.CurrentAccountMovementId,
        self.CurrentAccountId,
        self.Amount,
        self.MovementType,
        self.PaymentReason,
        self.Date,
        self.Description,
        self.CreatedByUser);
}
