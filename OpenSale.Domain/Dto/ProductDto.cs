using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record ProductDto(
    int ProductId,

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [StringLength(80, ErrorMessage = "A descrição pode ter no máximo 80 caracteres.")]
    string Description,

    [StringLength(20, ErrorMessage = "A descrição reduzida pode ter no máximo 20 caracteres.")]
    string DescriptionReduced,

    [Range(0.0001, double.MaxValue, ErrorMessage = "A quantidade de venda deve ser maior que zero.")]
    decimal SaleQuantity,

    [Range(0.0001, double.MaxValue, ErrorMessage = "A quantidade de compra deve ser maior que zero.")]
    decimal PurchaseQuantity,

    bool HasStock,

    bool IsFractioned,

    bool HasScaleIntegration,

    bool HasPDVIntegration,

    [Range(0, 100, ErrorMessage = "O desconto máximo deve estar entre 0 e 100.")]
    decimal MaxDiscount,

    DateTime InactivationDate,

    [Range(0, double.MaxValue, ErrorMessage = "O estoque mínimo deve ser positivo.")]
    decimal MinStock,

    [Range(0, double.MaxValue, ErrorMessage = "O estoque máximo deve ser positivo.")]
    [GreaterThanOrEqualTo(nameof(MinStock), ErrorMessage = "O estoque máximo não pode ser menor que o estoque mínimo.")]
    decimal MaxStock,

    [Range(0, double.MaxValue, ErrorMessage = "O peso líquido deve ser positivo.")]
    decimal NetWeight,

    [Range(0, double.MaxValue, ErrorMessage = "O peso bruto deve ser positivo.")]
    [GreaterThanOrEqualTo(nameof(NetWeight), ErrorMessage = "O peso líquido não pode ser maior que o peso bruto.")]
    decimal GrossWeight,

    byte[] Image,

    [Range(1, int.MaxValue, ErrorMessage = "O campo 'Marca' é obrigatório.")]
    int BrandId,

    [Range(1, int.MaxValue, ErrorMessage = "O campo 'Seção' é obrigatório.")]
    int SectionId,

    [Range(1, int.MaxValue, ErrorMessage = "O campo 'Grupo' é obrigatório.")]
    int GroupId,

    [Range(1, int.MaxValue, ErrorMessage = "O campo 'Subgrupo' é obrigatório.")]
    int SubgroupId,

    int? CSTId,

    [Range(1, int.MaxValue, ErrorMessage = "O campo 'Classificação Tributária' é obrigatório.")]
    int TaxClassificationId,

    int? ImpostoFederalId,

    [Range(1, int.MaxValue, ErrorMessage = "O campo 'NCM' é obrigatório.")]
    int NCMId,

    [Range(1, int.MaxValue, ErrorMessage = "O campo 'CEST' é obrigatório.")]
    int CestId,

    [Range(1, int.MaxValue, ErrorMessage = "O campo 'Unidade de Venda' é obrigatório.")]
    int SaleUnitId,

    [Range(1, int.MaxValue, ErrorMessage = "O campo 'Unidade de Compra' é obrigatório.")]
    int PurchaseUnitId,

    [Range(1, int.MaxValue, ErrorMessage = "O campo 'Tributação' é obrigatório.")]
    int TributacaoId,

    int? SimilarId,

    ICollection<EANDto> EANs,

    ICollection<ProductPriceDto> Prices,

    ICollection<ProductSupplierDto> Suppliers
);

public static partial class ModelMapper
{
    public static Result<Product, List<ValidationResult>> ToDomain(this ProductDto self)
    {
        var errors = new List<ValidationResult>();
        var failed = new HashSet<string>();
        ICollection<EAN> eANsDomain = [.. self.EANs.Select(e => e.ToDomain().Collect(errors, failed, "EANs")!)];
        ICollection<ProductPrice> pricesDomain = [.. self.Prices.Select(e => e.ToDomain().Collect(errors, failed, "Prices")!)];
        ICollection<ProductSupplier> suppliersDomain = [.. self.Suppliers.Select(e => e.ToDomain().Collect(errors, failed, "Suppliers")!)];

        return Combine(Product.Create(
            self.ProductId,
            self.Description,
            self.DescriptionReduced,
            self.SaleQuantity,
            self.PurchaseQuantity,
            self.HasStock,
            self.IsFractioned,
            self.HasScaleIntegration,
            self.HasPDVIntegration,
            self.MaxDiscount,
            self.InactivationDate,
            self.MinStock,
            self.MaxStock,
            self.NetWeight,
            self.GrossWeight,
            self.Image,
            self.BrandId,
            self.SectionId,
            self.GroupId,
            self.SubgroupId,
            self.CSTId,
            self.TaxClassificationId,
            self.ImpostoFederalId,
            self.NCMId,
            self.CestId,
            self.SaleUnitId,
            self.PurchaseUnitId,
            self.TributacaoId,
            self.SimilarId,
            eANsDomain,
            pricesDomain,
            suppliersDomain), errors, failed);
    }

    public static ProductDto ToDto(this Product self) => new(
        self.ProductId,
        self.Description,
        self.DescriptionReduced,
        self.SaleQuantity,
        self.PurchaseQuantity,
        self.HasStock,
        self.IsFractioned,
        self.HasScaleIntegration,
        self.HasPDVIntegration,
        self.MaxDiscount,
        self.InactivationDate,
        self.MinStock,
        self.MaxStock,
        self.NetWeight,
        self.GrossWeight,
        self.Image,
        self.BrandId,
        self.SectionId,
        self.GroupId,
        self.SubgroupId,
        self.CSTId,
        self.TaxClassificationId,
        self.ImpostoFederalId,
        self.NCMId,
        self.CestId,
        self.SaleUnitId,
        self.PurchaseUnitId,
        self.TributacaoId,
        self.SimilarId,
        [.. self.EANs.Select(e => e.ToDto())],
        [.. self.Prices.Select(e => e.ToDto())],
        [.. self.Suppliers.Select(e => e.ToDto())]);
}
