using System.ComponentModel.DataAnnotations;
using OpenSale.Components.Pages.CEST.Data;
using OpenSale.Components.Pages.NCM.Data;

namespace OpenSale.DTO;

public class ProductBatchAlteringDTO : BaseDTO, IValidatableObject
{
    public override bool Equals(object? obj) => 
        obj is ProductBatchAlteringDTO other && Id == other.Id;
    public override int GetHashCode() => 
        Id.GetHashCode();
    public string? Description { get; set; }
    public string? DescriptionReduced { get; set; }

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
    public Guid SaleUnitId { get; set; }
    public Guid PurchaseUnitId { get; set; }
    public Guid CSTId { get; set; }
    public Guid TaxClassificationId { get; set; }
    public Guid NCMId { get; set; }
    public Guid CestId { get; set; }
    public Guid BrandId { get; set; }
    public Guid SectionId { get; set; }
    public Guid GroupId { get; set; }
    public Guid SubgroupId { get; set; }
    public Guid TributacaoId { get; set; }
    public Guid ImpostoFederalId { get; set; }
    public DateTime? InactivationDate { get; set; }
    public List<ProductSupplierDTO>? Suppliers { get; set; }
    public ProductUnitDTO? SaleUnit 
    { 
        get => field; 
        set
        {
            field = value;
            if (value is not null)
                SaleUnitId = value.Id;
        }
    } 
    
    public ProductUnitDTO? PurchaseUnit
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                PurchaseUnitId = value.Id;
        }
    }
    
    public List<EANDTO>? EANs { get; set; }
    public int EANFactor { get; set; } = 0;
    
    public BrandDTO? Brand
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                BrandId = value.Id;
        }
    }
    
    public SectionDTO? Section
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                SectionId = value.Id;
        }
    }
    
    public GroupDTO? Group
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                GroupId = value.Id;
        }
    }
    
    public SubgroupDTO? Subgroup
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                SubgroupId = value.Id;
        }
    }
    
    public CSTDTO? CST
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                CSTId = value.Id;
        }
    }
    
    public TaxClassificationDTO? TaxClassification
    { 
        get => field;
        set
        {
            field = value;
            if (value is not null)
                TaxClassificationId = value.Id;
        } 
    }
    
    public TributacaoDTO? Tributacao
    { 
        get => field;
        set
        {
            field = value;
            if (value is not null)
                TributacaoId = value.Id;
        } 
    }
    
    public ImpostoFederalDTO? ImpostoFederal
    { 
        get => field;
        set
        {
            field = value;
            if (value is not null)
                ImpostoFederalId = value.Id;
        } 
    }
    
    public NcmDTO? NCM
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                NCMId = value.Id;
        }
    }
    
    public CestDto? CEST
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                CestId = value.Id;
        }
    }
    
    public List<ProductPriceDTO>? Prices;
    public ProductPriceDTO? FirstPrice => Prices?.FirstOrDefault();
    public decimal? Price1 => FirstPrice?.SalePrice;
    public decimal? Price2 => FirstPrice?.SalePrice2;
    public decimal? Price3 => FirstPrice?.SalePrice3;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (GrossWeight > 0 && NetWeight > GrossWeight)
        {
            yield return new ValidationResult(
                "O peso líquido não pode ser maior que o peso bruto.",
                [nameof(NetWeight), nameof(GrossWeight)]
            );
        }

        if (SaleQuantity <= 0)
        {
            yield return new ValidationResult(
                "Quantidade de venda deve ser maior que zero.",
                [nameof(SaleQuantity)]
            );
        }

        if (PurchaseQuantity <= 0)
        {
            yield return new ValidationResult(
                "Quantidades de compra deve ser maior que zero.",
                [nameof(PurchaseQuantity)]
            );
        }

        if (MinStock > 0 && MaxStock > 0 && MinStock > MaxStock)
        {
            yield return new ValidationResult(
                "O estoque mínimo não pode ser maior que o estoque máximo.",
                [nameof(MinStock), nameof(MaxStock)]
            );
        }
    }
}