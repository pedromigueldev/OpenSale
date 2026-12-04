using System.ComponentModel.DataAnnotations;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record SaleUpload(
    [property: Key]
    int SaleUploadId,

    [Required(ErrorMessage = "Cabeçalho da venda é obrigatório.")]
    SaleHeaderUpload Header,

    ICollection<SaleItemUpload> Items,

    SalePaymentUpload? Payment,

    FiscalDataUpload? FiscalData,

    TefTransactionUpload? TefTransaction
) : BaseModel;
