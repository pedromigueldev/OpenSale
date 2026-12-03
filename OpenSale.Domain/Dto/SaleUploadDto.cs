using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record SaleUploadDto(
    int SaleUploadId,

    [Required(ErrorMessage = "Cabeçalho da venda é obrigatório.")]
    SaleHeaderUploadDto Header,

    ICollection<SaleItemUploadDto> Items,

    SalePaymentUploadDto? Payment,

    FiscalDataUploadDto? FiscalData,

    TefTransactionUploadDto? TefTransaction
);

public static partial class ModelMapper
{
    public static Result<SaleUpload, List<ValidationResult>> ToDomain(this SaleUploadDto self)
    {
        var errors = new List<ValidationResult>();
        var failed = new HashSet<string>();
        var headerDomain = self.Header?.ToDomain().Collect(errors, failed, "Header");
        ICollection<SaleItemUpload> itemsDomain = [.. self.Items.Select(e => e.ToDomain().Collect(errors, failed, "Items")!)];
        var paymentDomain = self.Payment?.ToDomain().Collect(errors, failed, "Payment");
        var fiscalDataDomain = self.FiscalData?.ToDomain().Collect(errors, failed, "FiscalData");
        var tefTransactionDomain = self.TefTransaction?.ToDomain().Collect(errors, failed, "TefTransaction");

        return Combine(SaleUpload.Create(
            self.SaleUploadId,
            headerDomain!,
            itemsDomain,
            paymentDomain,
            fiscalDataDomain,
            tefTransactionDomain), errors, failed);
    }

    public static SaleUploadDto ToDto(this SaleUpload self) => new(
        self.SaleUploadId,
        self.Header.ToDto(),
        [.. self.Items.Select(e => e.ToDto())],
        self.Payment?.ToDto(),
        self.FiscalData?.ToDto(),
        self.TefTransaction?.ToDto());
}
