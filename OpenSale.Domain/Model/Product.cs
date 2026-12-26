using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor(GenerateOptional=true)]
public partial record Product(
    [property: Key]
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

    int? PisCofinsTaxRuleId,

    [Range(1, int.MaxValue, ErrorMessage = "O campo 'NCM' é obrigatório.")]
    int NCMId,

    [Range(1, int.MaxValue, ErrorMessage = "O campo 'CEST' é obrigatório.")]
    int CestId,

    [Range(1, int.MaxValue, ErrorMessage = "O campo 'Unidade de Venda' é obrigatório.")]
    int SaleUnitId,

    [Range(1, int.MaxValue, ErrorMessage = "O campo 'Unidade de Compra' é obrigatório.")]
    int PurchaseUnitId,

    [Range(1, int.MaxValue, ErrorMessage = "O campo 'Tributação' é obrigatório.")]
    int TaxRuleId,

    int? SimilarId,

    ICollection<EAN> EANs,

    ICollection<ProductPrice> Prices,

    ICollection<ProductSupplier> Suppliers
) : BaseModel;
