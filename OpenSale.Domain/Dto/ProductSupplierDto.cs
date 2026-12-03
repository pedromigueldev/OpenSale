using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record ProductSupplierDto(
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
);

public static partial class ModelMapper
{
    public static Result<ProductSupplier, List<ValidationResult>> ToDomain(this ProductSupplierDto self)
    {
        return ProductSupplier.Create(
            self.ProductSupplierId,
            self.SupplierId,
            self.ProductId,
            self.SupplierSaleUnitId,
            self.Multiplier,
            self.ProductSupplierRefCode);
    }

    public static ProductSupplierDto ToDto(this ProductSupplier self) => new(
        self.ProductSupplierId,
        self.SupplierId,
        self.ProductId,
        self.SupplierSaleUnitId,
        self.Multiplier,
        self.ProductSupplierRefCode);
}
