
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
    Guid SimilarId,

    ProductFlags ProductFlags,
    
    List<string> EANs,
    [MinLength(1)] List<ProductApiPriceDTO> Prices,

    IFormFile? Image,
    // List<ProductSupplierDTO> Suppliers, will not create Suppliers <-> Product relationship in here. Moving to Suppliers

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

        foreach (var ean in EANs)
        {
            if (!string.IsNullOrEmpty(ean))
            {
                if (ean.Length != 8 && ean.Length != 13 && ean.Length != 14)
                {
                    yield return new ValidationResult(
                        "EAN has to be 8 (EAN-8), 13 (EAN-13) or 14 characters long.",
                        [nameof(EANs)]
                    );
                }

                if (ean.Length == 13 && !EANDTO.IsValidEAN13Checksum(ean))
                {
                    yield return new ValidationResult(
                        "Invalid EAN-13 verification digit.",
                        [nameof(EANs)]
                    );
                }

                if (ean.Length == 8 && !EANDTO.IsValidEAN8Checksum(ean))
                {
                    yield return new ValidationResult(
                        "Invalid EAN-8 verification digit.",
                        [nameof(EANs)]
                    );
                }
            }
        }
        yield break;
    }
}


public partial class ApiMapper {
    extension(ProductApiCreateDTO api)
    {
        public ProductDTO ToDomainDTO ()
        {
            using var stream = new MemoryStream();

            var domain = new ProductDTO()
            {

                Description = api.Description,
                DescriptionReduced = api.DescriptionReduced,
                SaleQuantity = api.SaleQuantity,
                PurchaseQuantity = api.PurchaseQuantity,
                HasStock = api.ProductFlags.HasStock,
                IsFractioned = api.ProductFlags.IsFractioned,
                HasScaleIntegration = api.ProductFlags.HasScaleIntegration,
                HasPDVIntegration = api.ProductFlags.HasPDVIntegration,
                MaxDiscount = api.MaxDiscount,

                MinStock = api.MinStock,
                MaxStock = api.MaxStock,
                NetWeight = api.NetWeight,
                GrossWeight = api.GrossWeight,

                EANs = [.. api.EANs.Select(e => new EANDTO () { EANString = e })],
                Prices = [.. api.Prices.Select(e => e.ToDomainDTO())],

                BrandId = api.BrandId,
                SectionId = api.SectionId,
                GroupId = api.GroupId,
                SubgroupId = api.SubgroupId,
                TaxClassificationId = api.TaxClassificationId,
                NCMId = api.NCMId,
                CestId = api.CestId,
                SaleUnitId = api.SaleUnitId,
                PurchaseUnitId = api.PurchaseUnitId,
                // Suppliers = api.Suppliers,
                SimilarId = api.SimilarId,
                TributacaoId = api.TributacaoId,
                ImpostoFederalId = api.ImpostoFederalId
            };

            api.Image?.CopyTo(stream);
            domain.Image = stream.ToArray();

            return domain;
        }
    }
}