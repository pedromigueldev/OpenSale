using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record SalePaymentUpload(
    [property: Key]
    int SalePaymentUploadId,

    [Range(1, int.MaxValue, ErrorMessage = "Sequencial do pagamento deve ser maior que zero.")]
    int PaymentSequential,

    int PaymentMethod,

    [Range(0.01, double.MaxValue, ErrorMessage = "Valor recebido deve ser maior que zero.")]
    [GreaterThanOrEqualTo(nameof(Change), ErrorMessage = "Troco não pode ser maior que o valor recebido.")]
    decimal AmountReceived,

    [Range(0, double.MaxValue, ErrorMessage = "Troco deve ser maior ou igual a zero.")]
    decimal Change,

    string Nsu,

    string AuthorizationCode,

    string CardBrand,

    [Range(0, 24, ErrorMessage = "Parcelas deve ser entre 0 e 24.")]
    int? Installments,

    string TxId,

    string E2EId,

    string AcquirerCnpj,

    int? TefTransactionId
) : BaseModel;
