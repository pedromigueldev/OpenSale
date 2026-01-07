using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using OpenSale.DTO;

namespace OpenSale.Model;

public class Product : BaseModel, IBaseModel<ProductDTO, Product>
{
    public string Description { get; set; } = String.Empty;
    public string DescriptionReduced { get; set; } = String.Empty;

    [ForeignKey("Brand")]
    public Guid BrandId { get; set; }
    [ForeignKey("Section")] 
    public Guid SectionId { get; set; }
    [ForeignKey("Group")]
    public Guid GroupId { get; set; }
    [ForeignKey("Subgroup")]
    public Guid SubgroupId { get; set; }

    public ProductUnit? SaleUnit { get; set; }
    public ProductUnit? PurchaseUnit { get; set; }
    public decimal SaleQuantity { get; set; }
    public decimal PurchaseQuantity { get; set; }
    public bool HasStock { get; set; }
    public bool IsFractioned { get; set; }
    public bool HasScaleIntegration { get; set; }
    public bool HasPDVIntegration { get; set; }
    public decimal MaxDiscount { get; set; }

    [ForeignKey("CST")]
    public Guid CSTId { get; set; }
    [ForeignKey("TaxClassification")]
    public Guid TaxClassificationId { get; set; }
    [ForeignKey("NCM")]
    public Guid NCMId { get; set; }
    [ForeignKey("Cest")]
    public Guid CestId { get; set; }

    public DateTime InactivationDate { get; set; }
    public decimal MinStock { get; set; }
    public decimal MaxStock { get; set; }
    public decimal NetWeight { get; set; }
    public decimal GrossWeight { get; set; }
    public byte[] Image { get; set; } = [];

    //Lazy load ---------------------------------
    public virtual Brand Brand { get; set; } = null!;
    public virtual List<EAN> EANs { get; set; } = [];
    public virtual Section Section { get; set; } = null!;
    public virtual Group Group { get; set; } = null!;
    public virtual Subgroup Subgroup { get; set; } = null!;
    public virtual CST CST { get; set; } = null!;
    public virtual TaxClassification TaxClassification { get; set; } = null!;
    public virtual NCM NCM { get; set; } = null!;
    public virtual CEST Cest { get; set; } = null!;
    public static Product DTOToModel(ProductDTO dto)
    {
        return new Product
        {
            Id = dto.Id,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            Description = dto.Description,
            DescriptionReduced = dto.DescriptionReduced,
            BrandId = dto.BrandId,
            SectionId = dto.SectionId,
            GroupId = dto.GroupId,
            SubgroupId = dto.SubgroupId,
            SaleUnit = dto.SaleUnit is not null ? ProductUnit.DTOToModel(dto.SaleUnit) : null,
            PurchaseUnit = dto.PurchaseUnit is not null ? ProductUnit.DTOToModel(dto.PurchaseUnit) : null,
            SaleQuantity = dto.SaleQuantity,
            PurchaseQuantity = dto.PurchaseQuantity,
            HasStock = dto.HasStock,
            IsFractioned = dto.IsFractioned,
            HasScaleIntegration = dto.HasScaleIntegration,
            HasPDVIntegration = dto.HasPDVIntegration,
            MaxDiscount = dto.MaxDiscount,
            CSTId = dto.CSTId,
            TaxClassificationId = dto.TaxClassificationId,
            NCMId = dto.NCMId,
            CestId = dto.CestId,
            InactivationDate = dto.InactivationDate,
            MinStock = dto.MinStock,
            MaxStock = dto.MaxStock,
            NetWeight = dto.NetWeight,
            GrossWeight = dto.GrossWeight,
            EANs = dto.EANs is not null ? dto.EANs.ConvertAll(eanDto => EAN.DTOToModel(eanDto)) : []
            // Image is intentionally excluded from DTO for performance
        };
    }

    public static ProductDTO ModelToDTO(Product model)
    {
        var dto = new ProductDTO
        {
            Id = model.Id,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            ShortId = model.ShortId,
            Description = model.Description,
            DescriptionReduced = model.DescriptionReduced,
            BrandId = model.BrandId,
            SectionId = model.SectionId,
            GroupId = model.GroupId,
            SubgroupId = model.SubgroupId,
            SaleUnit = model.SaleUnit is not null ? ProductUnit.ModelToDTO(model.SaleUnit) : null,
            PurchaseUnit = model.PurchaseUnit is not null ? ProductUnit.ModelToDTO(model.PurchaseUnit) : null,
            SaleQuantity = model.SaleQuantity,
            PurchaseQuantity = model.PurchaseQuantity,
            HasStock = model.HasStock,
            IsFractioned = model.IsFractioned,
            HasScaleIntegration = model.HasScaleIntegration,
            HasPDVIntegration = model.HasPDVIntegration,
            MaxDiscount = model.MaxDiscount,
            CSTId = model.CSTId,
            TaxClassificationId = model.TaxClassificationId,
            NCMId = model.NCMId,
            CestId = model.CestId,
            InactivationDate = model.InactivationDate,
            MinStock = model.MinStock,
            MaxStock = model.MaxStock,
            NetWeight = model.NetWeight,
            GrossWeight = model.GrossWeight,
            EANs = model.EANs != null ? model.EANs.ConvertAll(ean => EAN.ModelToDTO(ean)) : []
            // Navigation properties are optional and can be loaded separately
        };

        // Optional: Load navigation properties if they're available
        if (model.Brand != null)
        {
            dto.Brand = Brand.ModelToDTO(model.Brand);
        }
        
        if (model.Section != null)
        {
            dto.Section = Section.ModelToDTO(model.Section);
        }
        
        // Add similar checks for other navigation properties as needed

        return dto;
    }

    public void SetFromDTO(ProductDTO dto)
    {
        Description = dto.Description;
        DescriptionReduced = dto.DescriptionReduced;
        BrandId = dto.BrandId;
        SectionId = dto.SectionId;
        GroupId = dto.GroupId;
        SubgroupId = dto.SubgroupId;
        SaleUnit = dto.SaleUnit is not null ? ProductUnit.DTOToModel(dto.SaleUnit) : null;
        PurchaseUnit = dto.PurchaseUnit is not null ? ProductUnit.DTOToModel(dto.PurchaseUnit) : null;
        SaleQuantity = dto.SaleQuantity;
        PurchaseQuantity = dto.PurchaseQuantity;
        HasStock = dto.HasStock;
        IsFractioned = dto.IsFractioned;
        HasScaleIntegration = dto.HasScaleIntegration;
        HasPDVIntegration = dto.HasPDVIntegration;
        MaxDiscount = dto.MaxDiscount;
        CSTId = dto.CSTId;
        TaxClassificationId = dto.TaxClassificationId;
        NCMId = dto.NCMId;
        CestId = dto.CestId;
        InactivationDate = dto.InactivationDate;
        MinStock = dto.MinStock;
        MaxStock = dto.MaxStock;
        NetWeight = dto.NetWeight;
        GrossWeight = dto.GrossWeight;
        // Image is not set from DTO
    }
}