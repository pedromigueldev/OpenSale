using System.ComponentModel.DataAnnotations;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

public readonly record struct Visa;
public readonly record struct Mastercard;

public union CardNumber(string);

public readonly union CardType(Visa, Mastercard);
public partial record CreditCardInfo(CardType CardType, CardNumber CardNumber);

public union Pix(string);

public union CheckNumber(int);
public readonly record struct Cash;

public union DebtPaymentMethod(Pix, Cash, CheckNumber, CreditCardInfo);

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

    // DebtPaymentMethod DebtPaymentMethod
) : BaseModel;
