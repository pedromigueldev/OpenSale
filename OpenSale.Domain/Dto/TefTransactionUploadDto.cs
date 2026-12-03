using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using OpenSale.Domain.Common;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record TefTransactionUploadDto(
    int TefTransactionUploadId,

    int PosNumber,

    DateTime TefDate,

    [Range(1, int.MaxValue, ErrorMessage = "TEF sequential must be greater than 0")]
    int TefSequential,

    int? PaymentSequential,

    string TefOrderId,

    [EnumDataType(typeof(TefModality), ErrorMessage = "Modalidade TEF inválida.")]
    TefModality? Modality,

    [Required(AllowEmptyStrings = false, ErrorMessage = "Payment method is required")]
    string PaymentMethod,

    [EnumDataType(typeof(TefTransactionType), ErrorMessage = "Tipo de transação TEF inválido.")]
    TefTransactionType? TransactionType,

    int? Installments,

    [EnumDataType(typeof(TefStatus), ErrorMessage = "Status TEF inválido.")]
    TefStatus TefStatus,

    [RequiredWhenType(nameof(TefStatus), Common.TefStatus.Cancelled, ErrorMessage = "Transação cancelada precisa do motivo do cancelamento.")]
    string CancellationReason,

    [RequiredWhenType(nameof(TefStatus), Common.TefStatus.Authorized, ErrorMessage = "Transação autorizada precisa do NSU.")]
    [RequiredWhenType(nameof(TefStatus), Common.TefStatus.Processing, ErrorMessage = "Transação em processamento precisa do NSU.")]
    string Nsu,

    [RequiredWhenType(nameof(TefStatus), Common.TefStatus.Authorized, ErrorMessage = "Transação autorizada precisa do código de autorização.")]
    [RequiredWhenType(nameof(TefStatus), Common.TefStatus.Processing, ErrorMessage = "Transação em processamento precisa do código de autorização.")]
    string AuthorizationCode,

    string CardBrand,

    string AcquirerCnpj,

    int? SaleHeaderId
);

public static partial class ModelMapper
{
    public static Result<TefTransactionUpload, List<ValidationResult>> ToDomain(this TefTransactionUploadDto self)
    {
        return TefTransactionUpload.Create(
            self.TefTransactionUploadId,
            self.PosNumber,
            self.TefDate,
            self.TefSequential,
            self.PaymentSequential,
            self.TefOrderId,
            self.Modality,
            self.PaymentMethod,
            self.TransactionType,
            self.Installments,
            self.TefStatus,
            self.CancellationReason,
            self.Nsu,
            self.AuthorizationCode,
            self.CardBrand,
            self.AcquirerCnpj,
            self.SaleHeaderId);
    }

    public static TefTransactionUploadDto ToDto(this TefTransactionUpload self) => new(
        self.TefTransactionUploadId,
        self.PosNumber,
        self.TefDate,
        self.TefSequential,
        self.PaymentSequential,
        self.TefOrderId,
        self.Modality,
        self.PaymentMethod,
        self.TransactionType,
        self.Installments,
        self.TefStatus,
        self.CancellationReason,
        self.Nsu,
        self.AuthorizationCode,
        self.CardBrand,
        self.AcquirerCnpj,
        self.SaleHeaderId);
}
