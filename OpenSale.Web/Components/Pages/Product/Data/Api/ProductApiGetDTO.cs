
using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Context;

namespace OpenSale.Web.DTO;

public sealed record EANAPIGetDTO(Guid Id, string Ean, decimal Mult);
public record ProductApiGetDTO(
    Guid Id,
    int ShortId,
    decimal MinStock,
    decimal MaxStock,
    Guid? SaleUnitId,
    Guid? PurchaseUnitId,
    decimal SaleQuantity,
    decimal PurchaseQuantity,
    decimal NetWeight,
    decimal GrossWeight,
    decimal MaxDiscount,
    Guid TaxClassificationId,
    Guid ImpostoFederalId,
    Guid NCMId,
    Guid CestId,
    Guid BrandId,
    Guid SectionId,
    Guid GroupId,
    Guid SubgroupId,
    Guid TributacaoId,
    Guid SimilarId,
    ProductFlags ProductFlags,
    List<EANAPIGetDTO> EANs,
    List<ProductApiGetPriceDTO> Prices,
    byte[]? Image,
    // List<ProductSupplierDTO> Suppliers, will not create Suppliers <-> Product relationship in here. Moving to Suppliers
    string Description = "",
    string DescriptionReduced = ""
);


public partial class ApiMapper {
    extension (ProductDTO domain)
    {
        public ProductApiGetDTO ToApiDTO ()
        {

            var product = new ProductApiGetDTO(
                Id: domain.Id,
                ShortId: domain.ShortId,
                Description: domain.Description,
                DescriptionReduced: domain.DescriptionReduced,
                SaleQuantity: domain.SaleQuantity,
                PurchaseQuantity: domain.PurchaseQuantity,
                ProductFlags: new ProductFlags(
                    HasStock: domain.HasStock,
                    IsFractioned: domain.IsFractioned,
                    HasScaleIntegration: domain.HasScaleIntegration,
                    HasPDVIntegration: domain.HasPDVIntegration
                ),
                MaxDiscount: domain.MaxDiscount,

                MinStock: domain.MinStock,
                MaxStock: domain.MaxStock,
                NetWeight: domain.NetWeight,
                GrossWeight: domain.GrossWeight,

                EANs: [.. domain.EANs.Select(e => new EANAPIGetDTO(e.Id, e.EANString, e.Factor) )],
                Prices: [.. domain.Prices.Select(e => e.ToApiDTO())],
                Image: domain.Image ?? [],

                BrandId: domain.BrandId,
                SectionId: domain.SectionId,
                GroupId: domain.GroupId,
                SubgroupId: domain.SubgroupId,
                TaxClassificationId: domain.TaxClassificationId,
                NCMId: domain.NCMId,
                CestId: domain.CestId,
                SaleUnitId: domain.SaleUnitId,
                PurchaseUnitId: domain.PurchaseUnitId,
                // Suppliers: domain.Suppliers,
                SimilarId: domain.SimilarId ?? Guid.Empty,
                TributacaoId: domain.TributacaoId,
                ImpostoFederalId: domain.ImpostoFederalId
            );

            return product;
        }
    }
}