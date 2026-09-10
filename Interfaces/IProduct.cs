using OpenSale.Components.Pages.CEST.Data;
using OpenSale.Components.Pages.NCM.Data;
using OpenSale.DTO;

namespace OpenSale.Interfaces;

public abstract class ACProductDTO : BaseDTO
{
    public string? Description { get; set; }
    public string? DescriptionReduced { get; set; }

    public int EANFactor { get; set; } = 0;
    public bool? hasState1, hasState2, hasState3, hasState4;
    public bool HasStock { get; set; }
    public bool IsFractioned { get; set; }
    public bool HasScaleIntegration { get; set; }
    public bool HasPDVIntegration { get; set; }

    public decimal? MinStock { get; set; }
    public decimal? MaxStock { get; set; }
    public decimal? SaleQuantity { get; set; }
    public decimal? PurchaseQuantity { get; set; }
    public decimal? NetWeight { get; set; }
    public decimal? GrossWeight { get; set; }
    public decimal? MaxDiscount { get; set; }

    public Guid? SaleUnitId { get; set; }
    public Guid? PurchaseUnitId { get; set; }

    public Guid TaxClassificationId { get; set; }
    public Guid NCMId { get; set; }
    public Guid CestId { get; set; }
    public Guid BrandId { get; set; }
    public Guid SectionId { get; set; }
    public Guid GroupId { get; set; }
    public Guid SubgroupId { get; set; }
    public Guid TributacaoId { get; set; }
    public Guid ImpostoFederalId { get; set; }
    public Guid SimilarId { get; set; }

    public DateTime? InactivationDate { get; set; }

    public byte[]? Image { get; set; }
    public List<ProductSupplierDTO>? Suppliers { get; set; }
    public List<EANDTO>? EANs { get; set; }

    public ProductUnitDTO? SaleUnit { get; set; }
    public ProductUnitDTO? PurchaseUnit { get; set; }

    public BrandDTO? Brand { get; set; }
    public SectionDTO? Section { get; set; }
    public GroupDTO? Group { get; set; }
    public SubgroupDTO? Subgroup { get; set; }

    public TaxClassificationDTO? TaxClassification { get; set; }
    public TributacaoDTO? Tributacao { get; set; }
    public ImpostoFederalDTO? ImpostoFederal { get; set; }

    public NcmDTO? NCM { get; set; }
    public CestDto? CEST { get; set; }

    public List<ProductPriceDTO>? Prices { get; set; }

    public ProductPriceDTO? FirstPrice { get; }
    public SimilarDTO? Similar
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                SimilarId = value.Id;
            else SimilarId = Guid.Empty;
        }
    }
    public decimal? Price1 { get; }
    public decimal? Price2 { get; }
    public decimal? Price3 { get; }
}