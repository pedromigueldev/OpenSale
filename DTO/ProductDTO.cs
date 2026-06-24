using System.ComponentModel.DataAnnotations;
using OpenSale.Model;

namespace OpenSale.DTO;

public sealed class NotEmptyGuidAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is Guid guid)
        {
            if (guid != Guid.Empty)
            {
                return ValidationResult.Success;
            }
            return new ValidationResult(
                ErrorMessage ?? $"O campo '{validationContext.DisplayName}' é obrigatório.",
                [validationContext.DisplayName]
            );
        }

        throw new InvalidOperationException("Cannot use with non Guid fields");
    }
}

public class ProductDTO : BaseDTO, IValidatableObject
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

    [Required]
    [NotEmptyGuid(ErrorMessage = "O campo 'CST' é obrigatório.")]
    public Guid CSTId { get; set; }
    [Required]
    [NotEmptyGuid(ErrorMessage = "O campo 'Classificação Tributária' é obrigatório.")]
    public Guid TaxClassificationId { get; set; }
    [Required]
    [NotEmptyGuid(ErrorMessage = "O campo 'NCM' é obrigatório.")]
    public Guid NCMId { get; set; }
    [Required]
    [NotEmptyGuid(ErrorMessage = "O campo 'CEST' é obrigatório.")]
    public Guid CestId { get; set; }
    [Required]
    [NotEmptyGuid(ErrorMessage = "O campo 'Marca' é obrigatório.")]
    public Guid BrandId { get; set; }
    [Required]
    [NotEmptyGuid(ErrorMessage = "O campo 'Seção' é obrigatório.")]
    public Guid SectionId { get; set; }
    [Required]
    [NotEmptyGuid(ErrorMessage = "O campo 'Grupo' é obrigatório.")]
    public Guid GroupId { get; set; }
    [Required]
    [NotEmptyGuid(ErrorMessage = "O campo 'Subgrupo' é obrigatório.")]
    public Guid SubgroupId { get; set; }
    public DateTime InactivationDate { get; set; }
    public List<ProductSupplierDTO> Suppliers { get; set; } = [];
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
    
    public List<EANDTO> EANs { get; set; } = [];
    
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
            {
                TaxClassificationId = value.Id;
                if (value.CST is not null)
                {
                    CST = value.CST;
                }
            }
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
    
    public CESTDTO? CEST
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
    
    public List<ProductPriceDTO> Prices = [];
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
        CST = dto.CST;
        TaxClassification = dto.TaxClassification;
        NCM = dto.NCM;
        CEST = dto.CEST;
        SaleUnit = dto.SaleUnit;
        PurchaseUnit = dto.PurchaseUnit;
        Suppliers = dto.Suppliers;
        Similar = dto.Similar;
    }
}