using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Components.Pages.CEST.Data;
using OpenSale.Web.Components.Pages.NCM.Data;
using OpenSale.Web.Extensions;
using OpenSale.Web.Interfaces;

namespace OpenSale.Web.DTO;

public class ProductDTO : BaseDTO, IProduct, IValidatableObject
{
    public override bool Equals(object? obj) => 
        obj is ProductDTO other && Id == other.Id;
    public override int GetHashCode() => 
        Id.GetHashCode();

    [Required(ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [StringLength(80, ErrorMessage = "A descrição pode ter no máximo 80 caracteres.")]
    public string Description { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "A descrição reduzida pode ter no máximo 20 caracteres.")]
    public string DescriptionReduced { get; set; } = string.Empty;
    public byte[] Image { get; set; } = [];
    public bool HasStock { get; set; }
    public bool IsFractioned { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "O estoque mínimo deve ser positivo.")]
    public decimal MinStock { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "O estoque máximo deve ser positivo.")]
    public decimal MaxStock { get; set; }

    [Required(ErrorMessage = "O campo 'Unidade de Venda' é obrigatório.")]
    public Guid? SaleUnitId { get; set; }
    
    [Required(ErrorMessage = "O campo 'Unidade de Compra' é obrigatório.")]
    public Guid? PurchaseUnitId { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "A quantidade de venda deve ser positiva.")]
    public decimal SaleQuantity { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "A quantidade de compra deve ser positiva.")]
    public decimal PurchaseQuantity { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "O peso líquido deve ser positivo.")]
    public decimal NetWeight { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "O peso bruto deve ser positivo.")]
    public decimal GrossWeight { get; set; }

    public bool HasScaleIntegration { get; set; }
    public bool HasPDVIntegration { get; set; }

    [Range(0, 100, ErrorMessage = "O desconto máximo deve estar entre 0 e 100.")]
    public decimal MaxDiscount { get; set; }

    [NotEmptyGuid(ErrorMessage = "O campo 'Classificação Tributária' é obrigatório.")]
    public Guid TaxClassificationId { get; set; }
    //TODO: [NotEmptyGuid(ErrorMessage = "O campo 'Imposto Federal' é obrigatório.")]
    public Guid ImpostoFederalId { get; set; }
    [NotEmptyGuid(ErrorMessage = "O campo 'NCM' é obrigatório.")]
    public Guid NCMId { get; set; }
    [NotEmptyGuid(ErrorMessage = "O campo 'CEST' é obrigatório.")]
    public Guid CestId { get; set; }
    [NotEmptyGuid(ErrorMessage = "O campo 'Marca' é obrigatório.")]
    public Guid BrandId { get; set; }
    [NotEmptyGuid(ErrorMessage = "O campo 'Seção' é obrigatório.")]
    public Guid SectionId { get; set; }
    [NotEmptyGuid(ErrorMessage = "O campo 'Grupo' é obrigatório.")]
    public Guid GroupId { get; set; }
    [NotEmptyGuid(ErrorMessage = "O campo 'Subgrupo' é obrigatório.")]
    public Guid SubgroupId { get; set; }
    [NotEmptyGuid(ErrorMessage = "O campo 'Tributação' é obrigatório.")]
    public Guid TributacaoId { get; set; }
    public DateTime InactivationDate { get; set; }
    public List<ProductSupplierDTO> Suppliers { get; set; } = [];
    public List<EANDTO> EANs { get; set; } = [];
    public List<ProductPriceDTO> Prices { get; set; } = [];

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
    
    public TaxClassificationDTO? TaxClassification
    {
        get;
        set
        {
            field = value;
            if (value is not null)
                TaxClassificationId = value.Id;
        } 
    }

    public TributacaoDTO? Tributacao
    {
        get;
        set
        {
            field = value;
            if (value is not null)
                TributacaoId = value.Id;
        } 
    }

    public ImpostoFederalDTO? ImpostoFederal
    {
        get;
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

    public Guid? SimilarId
    {
        get => field;
        set
        {
            field = value;
            if (value == Guid.Empty)
                field = null;
        }
    }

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
    
    public ProductPriceDTO? FirstPrice => Prices.FirstOrDefault();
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
    
    public void SetFromDTO(ProductDTO dto)
    {
        Id = dto.Id;
        ShortId = dto.ShortId;
        Description = dto.Description;
        DescriptionReduced = dto.DescriptionReduced;
        SaleQuantity = dto.SaleQuantity;
        PurchaseQuantity = dto.PurchaseQuantity;
        HasStock = dto.HasStock;
        IsFractioned = dto.IsFractioned;
        HasScaleIntegration = dto.HasScaleIntegration;
        HasPDVIntegration = dto.HasPDVIntegration;
        MaxDiscount = dto.MaxDiscount;
        InactivationDate = dto.InactivationDate;
        MinStock = dto.MinStock;
        MaxStock = dto.MaxStock;
        NetWeight = dto.NetWeight;
        GrossWeight = dto.GrossWeight;
        Image = dto.Image;
        EANs = dto.EANs;
        Prices = dto.Prices;

        // autoset id
        Brand = dto.Brand;
        Section = dto.Section;
        Group = dto.Group;
        Subgroup = dto.Subgroup;
        TaxClassification = dto.TaxClassification;
        NCM = dto.NCM;
        CEST = dto.CEST;
        SaleUnit = dto.SaleUnit;
        PurchaseUnit = dto.PurchaseUnit;
        Suppliers = dto.Suppliers;
        Similar = dto.Similar;
        Tributacao = dto.Tributacao;
        ImpostoFederal = dto.ImpostoFederal;
    }

    //Explicit IProduct implementation. It bridges non-nullable public API to nullable interface contract.

    string? IProduct.Description
    {
        get => Description;
        set => Description = value ?? string.Empty;
    }

    string? IProduct.DescriptionReduced
    {
        get => DescriptionReduced;
        set => DescriptionReduced = value ?? string.Empty;
    }

    decimal? IProduct.MinStock
    {
        get => MinStock;
        set => MinStock = value ?? 0m;
    }

    decimal? IProduct.MaxStock
    {
        get => MaxStock;
        set => MaxStock = value ?? 0m;
    }

    decimal? IProduct.SaleQuantity
    {
        get => SaleQuantity;
        set => SaleQuantity = value ?? 0m;
    }

    decimal? IProduct.PurchaseQuantity
    {
        get => PurchaseQuantity;
        set => PurchaseQuantity = value ?? 0m;
    }

    decimal? IProduct.NetWeight
    {
        get => NetWeight;
        set => NetWeight = value ?? 0m;
    }

    decimal? IProduct.GrossWeight
    {
        get => GrossWeight;
        set => GrossWeight = value ?? 0m;
    }

    decimal? IProduct.MaxDiscount
    {
        get => MaxDiscount;
        set => MaxDiscount = value ?? 0m;
    }

    Guid IProduct.SaleUnitId
    {
        get => SaleUnitId ?? Guid.Empty;
        set => SaleUnitId = value == Guid.Empty ? null : value;
    }

    Guid IProduct.PurchaseUnitId
    {
        get => PurchaseUnitId ?? Guid.Empty;
        set => PurchaseUnitId = value == Guid.Empty ? null : value;
    }

    Guid IProduct.SimilarId
    {
        get => SimilarId ?? Guid.Empty;
        set => SimilarId = value == Guid.Empty ? null : value;
    }

    DateTime IProduct.InactivationDate
    {
        get => InactivationDate;
        set => InactivationDate = value;
    }

    List<ProductSupplierDTO>? IProduct.Suppliers
    {
        get => Suppliers;
        set => Suppliers = value ?? [];
    }

    List<EANDTO>? IProduct.EANs
    {
        get => EANs;
        set => EANs = value ?? [];
    }

    List<EANDTO> IProduct.EanGetter
    {
        get => EANs;
        set => EANs = value ?? [];
    }

    List<ProductPriceDTO>? IProduct.Prices
    {
        get => Prices;
        set => Prices = value ?? [];
    }

    SimilarDTO? IProduct.Similar
    {
        get => Similar;
        set => Similar = value;
    }

    // EANFactor is not a member of ProductDTO. Add a backing field
    // so it can satisfy the interface contract.
    private int _eanFactor;
    int IProduct.EANFactor
    {
        get => _eanFactor;
        set => _eanFactor = value;
    }
    public bool? HasState1 { get; set; }
    public bool? HasState2 { get; set; }
    public bool? HasState3 { get; set; }
    public bool? HasState4 { get; set; }
}