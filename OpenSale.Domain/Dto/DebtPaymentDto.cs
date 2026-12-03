using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record DebtPaymentDto(
    int DebtPaymentId,

    [Range(1, int.MaxValue, ErrorMessage = "Débito é obrigatório.")]
    int DebtId,

    [Range(0.01, double.MaxValue, ErrorMessage = "Valor do pagamento deve ser maior que zero.")]
    decimal Amount,

    DateTime PaymentDate,

    string? CreatedByUser
);

public static partial class ModelMapper
{
    public static Result<DebtPayment, List<ValidationResult>> ToDomain(this DebtPaymentDto self)
    {
        return DebtPayment.Create(
            self.DebtPaymentId,
            self.DebtId,
            self.Amount,
            self.PaymentDate,
            self.CreatedByUser);
    }

    public static DebtPaymentDto ToDto(this DebtPayment self) => new(
        self.DebtPaymentId,
        self.DebtId,
        self.Amount,
        self.PaymentDate,
        self.CreatedByUser);
}
