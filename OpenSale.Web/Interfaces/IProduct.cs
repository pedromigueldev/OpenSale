using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Components.Pages.CEST.Data;
using OpenSale.Web.Components.Pages.NCM.Data;
using OpenSale.Web.DTO;

namespace OpenSale.Web.Interfaces;

public interface IProduct : IEntity
{
    string? Description { get; set; }
    string? DescriptionReduced { get; set; }
    bool? HasState1 { get; set; } 
    bool? HasState2 { get; set; } 
    bool? HasState3 { get; set; } 
    bool? HasState4 { get; set; } 
    
    bool HasStock { get; set; }
    bool IsFractioned { get; set; }
    bool HasScaleIntegration { get; set; }
    bool HasPDVIntegration { get; set; }
    decimal? MinStock { get; set; }
    decimal? MaxStock { get; set; }
    decimal? SaleQuantity { get; set; }
    decimal? PurchaseQuantity { get; set; }
    decimal? NetWeight { get; set; }
    decimal? GrossWeight { get; set; }
    decimal? MaxDiscount { get; set; }
    Guid SaleUnitId { get; set; }
    Guid PurchaseUnitId { get; set; }
    Guid TaxClassificationId { get; set; }
    Guid ImpostoFederalId { get; set; }
    Guid NCMId { get; set; }
    Guid CestId { get; set; }
    Guid BrandId { get; set; }
    Guid SectionId { get; set; }
    Guid GroupId { get; set; }
    Guid SubgroupId { get; set; }
    Guid TributacaoId { get; set; }
    Guid SimilarId { get; set; }
    DateTime InactivationDate { get; set; }
    List<ProductSupplierDTO>? Suppliers { get; set; }
    ProductUnitDTO? SaleUnit { get; set; }
    ProductUnitDTO? PurchaseUnit { get; set; }
    List<EANDTO>? EANs { get; set; }
    List<EANDTO> EanGetter { get => EANs ?? []; set => EANs = value; }
    BrandDTO? Brand { get; set; }
    SectionDTO? Section { get; set; }
    GroupDTO? Group { get; set; }
    SubgroupDTO? Subgroup { get; set; }
    TaxClassificationDTO? TaxClassification { get; set; }
    TributacaoDTO? Tributacao { get; set; }
    SimilarDTO? Similar { get; set; }
    ImpostoFederalDTO? ImpostoFederal { get; set; }
    NcmDTO? NCM { get; set; }
    CestDto? CEST { get; set; }
    List<ProductPriceDTO>? Prices { get; set; }
    ProductPriceDTO? FirstPrice { get; }
    decimal? Price1 { get; }
    decimal? Price2 { get; }
    decimal? Price3 { get; }
    int EANFactor { get; set; }
    byte[] Image { get; set; }
}