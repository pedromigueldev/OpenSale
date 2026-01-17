using System.ComponentModel.DataAnnotations;
using OpenSale.Model;

namespace OpenSale.DTO;

public sealed class NotEmptyGuidAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is Guid guid && guid != Guid.Empty)
            return ValidationResult.Success;

        return new ValidationResult(
            ErrorMessage ?? $"O campo '{validationContext.DisplayName}' é obrigatório.");
    }
}

public class ProductDTO : BaseDTO, IValidatableObject
{
    [Required(ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [StringLength(500, ErrorMessage = "A descrição pode ter no máximo 500 caracteres.")]
    public string Description { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "A descrição reduzida pode ter no máximo 200 caracteres.")]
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

    public ProductUnitDTO? SaleUnit { 
        get => field; 
        set {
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
    public BrandDTO Brand { get; set; } = default!;
    public SectionDTO Section { get; set; } = default!;
    public GroupDTO Group { get; set; } = default!;
    public SubgroupDTO Subgroup { get; set; } = default!;
    public CSTDTO CST { get; set; } = default!;
    public TaxClassificationDTO TaxClassification { 
        get => field; 
        set
        {
            field = value;
            if (value is not null && value.CST is not null)
                CST = value.CST;
        } 
    } = default!;
    public NcmDTO NCM { get; set; } = default!;
    public CESTDTO CEST { get; set; } = new CESTDTO();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (GrossWeight > 0 && NetWeight > GrossWeight)
        {
            yield return new ValidationResult(
                "O peso líquido não pode ser maior que o peso bruto.",
                [nameof(NetWeight), nameof(GrossWeight)]
            );
        }

        if (SaleQuantity <= 0 && PurchaseQuantity <= 0)
        {
            yield return new ValidationResult(
                "Pelo menos uma das quantidades (venda ou compra) deve ser maior que zero.",
                [nameof(SaleQuantity), nameof(PurchaseQuantity)]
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

        if (dto.Brand is not null)
        {
            BrandId = dto.Brand.Id;
            Brand = dto.Brand;
        }

        if (dto.Section is not null)
        {
            SectionId = dto.Section.Id;
            Section = dto.Section;
        }
        
        if (dto.Group is not null)
        {
            GroupId = dto.Group.Id;
            Group = dto.Group;
        }

        if (dto.Subgroup is not null)
        {
            SubgroupId = dto.Subgroup.Id;
            Subgroup = dto.Subgroup;
        }

        if (dto.CST is not null)
        {
            CSTId = dto.CST.Id;
            CST = dto.CST;
        }

        if (dto.TaxClassification is not null)
        {
            TaxClassificationId = dto.TaxClassification.Id;
            TaxClassification = dto.TaxClassification;
        }

        if (dto.NCM is not null)
        {
            NCMId = dto.NCM.Id;
            NCM = dto.NCM;
        }

        if (dto.CEST is not null)
        {
            CestId = dto.CEST.Id;
            CEST = dto.CEST;
        }
        
        if (dto.SaleUnit is not null)
        {
            SaleUnitId = dto.SaleUnit.Id;
            SaleUnit = dto.SaleUnit;
        }

        if (dto.PurchaseUnit is not null)
        {
            PurchaseUnitId = dto.PurchaseUnit.Id;
            PurchaseUnit = dto.PurchaseUnit;
        }
    }
}