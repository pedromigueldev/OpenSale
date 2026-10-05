
using System.ComponentModel.DataAnnotations;
using OpenSale.Context;
using OpenSale.Extensions;

namespace OpenSale.DTO;

public sealed record ProductFlags (
    bool HasStock,
    bool IsFractioned,
    bool HasScaleIntegration,
    bool HasPDVIntegration
);

public record ProductApiCreateDTO(
    [Range(0, double.MaxValue)]
    decimal MinStock,
    [Range(0, double.MaxValue)]
    decimal MaxStock,
    [Required]
    Guid? SaleUnitId,
    [Required]
    Guid? PurchaseUnitId,
    [Range(0, double.MaxValue)]
    decimal SaleQuantity,
    [Range(0, double.MaxValue)]
    decimal PurchaseQuantity,
    [Range(0, double.MaxValue)]
    decimal NetWeight,
    [Range(0, double.MaxValue)]
    decimal GrossWeight,
    [Range(0, 100)]
    decimal MaxDiscount,
    [NotEmptyGuid]
    Guid TaxClassificationId,
    Guid ImpostoFederalId,
    [NotEmptyGuid]
    Guid NCMId,
    [NotEmptyGuid]
    Guid CestId,
    [NotEmptyGuid]
    Guid BrandId,
    [NotEmptyGuid]
    Guid SectionId,
    [NotEmptyGuid]
    Guid GroupId,
    [NotEmptyGuid]
    Guid SubgroupId,
    [NotEmptyGuid]
    Guid TributacaoId,
    [NotEmptyGuid]
    Guid StoreId,

    ProductFlags ProductFlags,
    List<ProductSupplierDTO> Suppliers,
    List<EANDTO> EANs,
    List<ProductPriceDTO> Prices,
    byte[] Image,

    [StringLength(80)] string Description = "",
    [StringLength(20)] string DescriptionReduced = ""
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var context = validationContext.GetRequiredService<ApiContext>() 
            ?? throw new Exception("Cannot run validation without required service ApiContext.");
            
        if (!context.Store.Any(e => e.Id == StoreId)) 
            yield return new ($"Store {StoreId} does not exists", [nameof (StoreId)]);
        if (!context.Tributacao.Any(e => e.Id == TributacaoId)) 
            yield return new ($"Tributacao {TributacaoId} does not exists", [nameof (TributacaoId)]);
        if (!context.Subgroup.Any(e => e.Id == SubgroupId)) 
            yield return new ($"Subgroup {SubgroupId} does not exists", [nameof (SubgroupId)]);
        if (!context.Group.Any(e => e.Id == GroupId)) 
            yield return new ($"Group {GroupId} does not exists", [nameof (GroupId)]);
        if (!context.Section.Any(e => e.Id == SectionId)) 
            yield return new ($"Section {SectionId} does not exists", [nameof (SectionId)]);
        if (!context.Brand.Any(e => e.Id == BrandId)) 
            yield return new ($"Brand {BrandId} does not exists", [nameof (BrandId)]);
        if (!context.Cest.Any(e => e.Id == CestId)) 
            yield return new ($"Cest {CestId} does not exists", [nameof (CestId)]);
        if (!context.NCM.Any(e => e.Id == NCMId)) 
            yield return new ($"NCM {NCMId} does not exists", [nameof (NCMId)]);
        if (!context.ImpostoFederal.Any(e => e.Id == ImpostoFederalId)) 
            yield return new ($"ImpostoFederal {ImpostoFederalId} does not exists", [nameof (ImpostoFederalId)]);
        if (!context.TaxClassification.Any(e => e.Id == TaxClassificationId)) 
            yield return new ($"TaxClassification {TaxClassificationId} does not exists", [nameof (TaxClassificationId)]);
        if (!context.ProductUnit.Any(e => e.Id == PurchaseUnitId)) 
            yield return new ($"PurchaseUnit {PurchaseUnitId} does not exists", [nameof (PurchaseUnitId)]);
        if (!context.ProductUnit.Any(e => e.Id == SaleUnitId)) 
            yield return new ($"SaleUnitId {PurchaseUnitId} does not exists", [nameof (SaleUnitId)]);

        yield break;
    }
}


public partial class ApiMapper {
    extension(ProductApiCreateDTO api)
    {
        public ProductDTO ToDomainDTO ()
        {
            return new ()
            {
                
            };
        }
    }
}