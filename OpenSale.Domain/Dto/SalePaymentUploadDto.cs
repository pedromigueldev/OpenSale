using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record SalePaymentUploadDto(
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
);

public static partial class ModelMapper
{
    public static Result<SalePaymentUpload, List<ValidationResult>> ToDomain(this SalePaymentUploadDto self)
    {
        return SalePaymentUpload.Create(
            self.SalePaymentUploadId,
            self.PaymentSequential,
            self.PaymentMethod,
            self.AmountReceived,
            self.Change,
            self.Nsu,
            self.AuthorizationCode,
            self.CardBrand,
            self.Installments,
            self.TxId,
            self.E2EId,
            self.AcquirerCnpj,
            self.TefTransactionId);
    }

    public static SalePaymentUploadDto ToDto(this SalePaymentUpload self) => new(
        self.SalePaymentUploadId,
        self.PaymentSequential,
        self.PaymentMethod,
        self.AmountReceived,
        self.Change,
        self.Nsu,
        self.AuthorizationCode,
        self.CardBrand,
        self.Installments,
        self.TxId,
        self.E2EId,
        self.AcquirerCnpj,
        self.TefTransactionId);
}
