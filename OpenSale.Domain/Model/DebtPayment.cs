using System.ComponentModel.DataAnnotations;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record DebtPayment(
    [property: Key]
    int DebtPaymentId,

    [Range(1, int.MaxValue, ErrorMessage = "Débito é obrigatório.")]
    int DebtId,

    [Range(0.01, double.MaxValue, ErrorMessage = "Valor do pagamento deve ser maior que zero.")]
    decimal Amount,

    DateTime PaymentDate,

    string? CreatedByUser
) : BaseModel;
