using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record SaleItemUploadDto(
    int SaleItemUploadId,

    [Range(1, int.MaxValue, ErrorMessage = "Sequencial do item deve ser maior que zero.")]
    int ItemSequential,

    int? ProductId,

    [StringLength(14, ErrorMessage = "EAN deve ter no máximo 14 caracteres.")]
    string Ean,

    [Required(AllowEmptyStrings = false, ErrorMessage = "Descrição do produto é obrigatória.")]
    [StringLength(500, MinimumLength = 1, ErrorMessage = "Descrição deve ter entre 1 e 500 caracteres.")]
    string ProductDescription,

    [StringLength(3, ErrorMessage = "Unidade deve ter no máximo 3 caracteres.")]
    string Unit,

    [Range(0.001, double.MaxValue, ErrorMessage = "Quantidade deve ser maior que zero.")]
    decimal Quantity,

    [Range(0, double.MaxValue, ErrorMessage = "Preço unitário deve ser maior ou igual a zero.")]
    decimal UnitPrice,

    [Range(0, double.MaxValue, ErrorMessage = "Desconto deve ser maior ou igual a zero.")]
    decimal Discount,

    [Range(0, double.MaxValue, ErrorMessage = "Acréscimo deve ser maior ou igual a zero.")]
    decimal Addition,

    [Range(0, double.MaxValue, ErrorMessage = "Total do item deve ser maior ou igual a zero.")]
    decimal TotalItem,

    bool IsCancelled,

    [StringLength(8, MinimumLength = 8, ErrorMessage = "NCM deve ter exatamente 8 caracteres.")]
    string Ncm,

    [StringLength(7, MinimumLength = 7, ErrorMessage = "CEST deve ter exatamente 7 caracteres.")]
    string Cest,

    [StringLength(4, MinimumLength = 4, ErrorMessage = "CFOP deve ter exatamente 4 caracteres.")]
    string Cfop,

    [StringLength(3, MinimumLength = 3, ErrorMessage = "CST deve ter exatamente 3 caracteres.")]
    string Cst,

    [StringLength(3, MinimumLength = 3, ErrorMessage = "CSOSN deve ter exatamente 3 caracteres.")]
    string Csosn,

    [StringLength(6, MinimumLength = 6, ErrorMessage = "Classificação tributária deve ter exatamente 6 caracteres.")]
    string TaxClassification,

    [Range(0, 100, ErrorMessage = "Alíquota PIS deve estar entre 0 e 100.")]
    decimal PisAliquot,

    [Range(0, 100, ErrorMessage = "Alíquota COFINS deve estar entre 0 e 100.")]
    decimal CofinsAliquot,

    [Range(0, 100, ErrorMessage = "Alíquota ICMS deve estar entre 0 e 100.")]
    decimal IcmsAliquot
);

public static partial class ModelMapper
{
    public static Result<SaleItemUpload, List<ValidationResult>> ToDomain(this SaleItemUploadDto self)
    {
        return SaleItemUpload.Create(
            self.SaleItemUploadId,
            self.ItemSequential,
            self.ProductId,
            self.Ean,
            self.ProductDescription,
            self.Unit,
            self.Quantity,
            self.UnitPrice,
            self.Discount,
            self.Addition,
            self.TotalItem,
            self.IsCancelled,
            self.Ncm,
            self.Cest,
            self.Cfop,
            self.Cst,
            self.Csosn,
            self.TaxClassification,
            self.PisAliquot,
            self.CofinsAliquot,
            self.IcmsAliquot);
    }

    public static SaleItemUploadDto ToDto(this SaleItemUpload self) => new(
        self.SaleItemUploadId,
        self.ItemSequential,
        self.ProductId,
        self.Ean,
        self.ProductDescription,
        self.Unit,
        self.Quantity,
        self.UnitPrice,
        self.Discount,
        self.Addition,
        self.TotalItem,
        self.IsCancelled,
        self.Ncm,
        self.Cest,
        self.Cfop,
        self.Cst,
        self.Csosn,
        self.TaxClassification,
        self.PisAliquot,
        self.CofinsAliquot,
        self.IcmsAliquot);
}
