using System.ComponentModel.DataAnnotations;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record ProductSupplier(
    [property: Key]
    int ProductSupplierId,

    [Range(1, int.MaxValue, ErrorMessage = "O fornecedor é obrigatório.")]
    int SupplierId,

    int ProductId,

    [Range(1, int.MaxValue, ErrorMessage = "A unidade de venda do fornecedor é obrigatória.")]
    int SupplierSaleUnitId,

    [Range(0.01, 1000, ErrorMessage = "O multiplicador deve estar entre 0.01 e 1000.")]
    decimal Multiplier,

    [Required(AllowEmptyStrings = false, ErrorMessage = "A referência do produto do fornecedor é obrigatória.")]
    string ProductSupplierRefCode
) : BaseModel
{
    public string Code => $"{SupplierId}:{ProductId}:{ProductSupplierRefCode}";
}
