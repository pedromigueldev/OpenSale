
using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Context;
using OpenSale.Web.Extensions;

namespace OpenSale.Web.DTO;

public sealed record EANAPIPutDTO([NotEmptyGuid] Guid Id, string Ean, decimal Mult);

public record ProductApiPutDTO(
    [NotEmptyGuid]
    Guid Id,
    int ShortId,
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
    [NotEmptyGuid]
    Guid NCMId,
    [NotEmptyGuid]
    Guid SectionId,
    [NotEmptyGuid]
    Guid ImpostoFederalId,
    [NotEmptyGuid]
    Guid TributacaoId,

    Guid BrandId,
    Guid CestId,
    Guid SimilarId,
    Guid GroupId,
    Guid SubgroupId,

    ProductFlags ProductFlags,
    
    List<EANAPIPutDTO> EANs,
    [MinLength(1)] List<ProductApiPutPriceDTO> Prices,

    byte[]? Image,
    // List<ProductSupplierDTO> Suppliers, will not create Suppliers <-> Product relationship in here. Moving to Suppliers

    [StringLength(80)] string Description = "",
    [StringLength(20)] string DescriptionReduced = ""
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var context = validationContext.GetRequiredService<ApiContext>() 
            ?? throw new Exception("Cannot run validation without required service ApiContext.");
            
        if (!context.Tributacao.Any(e => e.Id == TributacaoId)) 
            yield return new ($"Tributacao {TributacaoId} does not exists", [nameof (TributacaoId)]);
        if (!context.ImpostoFederal.Any(e => e.Id == ImpostoFederalId)) 
            yield return new ($"ImpostoFederal {ImpostoFederalId} does not exists", [nameof (ImpostoFederalId)]);
        if (!context.Section.Any(e => e.Id == SectionId)) 
            yield return new ($"Section {SectionId} does not exists", [nameof (SectionId)]);
        if (!context.NCM.Any(e => e.Id == NCMId)) 
            yield return new ($"NCM {NCMId} does not exists", [nameof (NCMId)]);
        if (!context.TaxClassification.Any(e => e.Id == TaxClassificationId)) 
            yield return new ($"TaxClassification {TaxClassificationId} does not exists", [nameof (TaxClassificationId)]);
        if (!context.ProductUnit.Any(e => e.Id == PurchaseUnitId)) 
            yield return new ($"PurchaseUnit {PurchaseUnitId} does not exists", [nameof (PurchaseUnitId)]);
        if (!context.ProductUnit.Any(e => e.Id == SaleUnitId)) 
            yield return new ($"SaleUnitId {PurchaseUnitId} does not exists", [nameof (SaleUnitId)]);

        foreach (var ean in EANs)
        {
            if (!string.IsNullOrEmpty(ean.Ean))
            {
                if (ean.Ean.Length != 8 && ean.Ean.Length != 13 && ean.Ean.Length != 14)
                {
                    yield return new ValidationResult(
                        "EAN has to be 8 (EAN-8), 13 (EAN-13) or 14 characters long.",
                        [nameof(EANs)]
                    );
                }

                if (ean.Ean.Length == 13 && !EANDTO.IsValidEAN13Checksum(ean.Ean))
                {
                    yield return new ValidationResult(
                        "Invalid EAN-13 verification digit.",
                        [nameof(EANs)]
                    );
                }

                if (ean.Ean.Length == 8 && !EANDTO.IsValidEAN8Checksum(ean.Ean))
                {
                    yield return new ValidationResult(
                        "Invalid EAN-8 verification digit.",
                        [nameof(EANs)]
                    );
                }
            }
        }
    }
}


public partial class ApiMapper {
    extension(ProductApiPutDTO api)
    {
        public ProductDTO ToDomainDTO ()
        {
            var domain = new ProductDTO()
            {
                Id = api.Id,
                ShortId = api.ShortId,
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

                EANs = [.. api.EANs.Select(e => new EANDTO () { EANString = e.Ean, Factor = e.Mult })],
                Prices = [.. api.Prices.Select(e => e.ToDomainDTO())],
                Image = api.Image ?? [],

                Brand = new () { Id = api.BrandId },
                Section = new () {Id = api.SectionId },
                Group = new () {Id = api.GroupId },
                Subgroup = new () {Id = api.SubgroupId },
                TaxClassification = new () {Id = api.TaxClassificationId },
                NCM = new () {Id = api.NCMId },
                CEST = new () { Id = api.CestId },
                SaleUnit = api.SaleUnitId is not null ? new () { Id = (Guid)api.SaleUnitId  } : null,
                PurchaseUnit = api.PurchaseUnitId is not null ? new () {Id = (Guid)api.PurchaseUnitId } : null,
                // Suppliers = api.Suppliers,
                Similar = new () {Id = api.SimilarId },
                Tributacao = new () {Id = api.TributacaoId },
                ImpostoFederal = new () {Id = api.ImpostoFederalId }
            };

            return domain;
        }
    }
}