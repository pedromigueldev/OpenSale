using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using OpenSale.DTO;

namespace OpenSale.Model;

public class Product : BaseModel, IBaseModel<ProductDTO, Product>
{
    public string Description { get; set; } = String.Empty;
    public string DescriptionReduced { get; set; } = String.Empty;

    [ForeignKey("Brand")]
    public Guid? BrandId { get; set; }
    [ForeignKey("Section")] 
    public Guid? SectionId { get; set; }
    [ForeignKey("Group")]
    public Guid? GroupId { get; set; }
    [ForeignKey("Subgroup")]
    public Guid? SubgroupId { get; set; }

    public decimal SaleQuantity { get; set; }
    public decimal PurchaseQuantity { get; set; }
    public bool HasStock { get; set; }
    public bool IsFractioned { get; set; }
    public bool HasScaleIntegration { get; set; }
    public bool HasPDVIntegration { get; set; }
    public decimal MaxDiscount { get; set; }

    [ForeignKey("CST")] public Guid? CSTId { get; set; }
    [ForeignKey("TaxClassification")] public Guid? TaxClassificationId { get; set; }
    [ForeignKey("NCM")] public Guid? NCMId { get; set; }
    [ForeignKey("Cest")] public Guid? CestId { get; set; }
    [ForeignKey("SaleUnit")] public Guid? SaleUnitId { get; set; }
    [ForeignKey("PurchaseUnit")] public Guid? PurchaseUnitId { get; set; }

    public DateTime InactivationDate { get; set; }
    public decimal MinStock { get; set; }
    public decimal MaxStock { get; set; }
    public decimal NetWeight { get; set; }
    public decimal GrossWeight { get; set; }
    public byte[] Image { get; set; } = [];

    //Lazy load ---------------------------------
    public ProductUnit? SaleUnit { get; set; }
    public ProductUnit? PurchaseUnit { get; set; }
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
        var model = new Product
        {
            Id = dto.Id,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            Description = dto.Description,
            DescriptionReduced = dto.DescriptionReduced,
            SaleQuantity = dto.SaleQuantity,
            PurchaseQuantity = dto.PurchaseQuantity,
            HasStock = dto.HasStock,
            IsFractioned = dto.IsFractioned,
            HasScaleIntegration = dto.HasScaleIntegration,
            HasPDVIntegration = dto.HasPDVIntegration,
            MaxDiscount = dto.MaxDiscount,
            InactivationDate = dto.InactivationDate,
            MinStock = dto.MinStock,
            MaxStock = dto.MaxStock,
            NetWeight = dto.NetWeight,
            GrossWeight = dto.GrossWeight,
            EANs = dto.EANs is not null ? dto.EANs.ConvertAll(eanDto => EAN.DTOToModel(eanDto)) : [],
            Image = dto.Image
        };

        if (dto.Brand is not null)
            model.BrandId = dto.Brand.Id;

        if (dto.Section is not null)
            model.SectionId = dto.Section.Id;
        
        if (dto.Group is not null)
            model.GroupId = dto.Group.Id;

        if (dto.Subgroup is not null)
            model.SubgroupId = dto.Subgroup.Id;

        if (dto.CST is not null)
            model.CSTId = dto.CST.Id;

        if (dto.TaxClassification is not null)
            model.TaxClassificationId = dto.TaxClassification.Id;

        if (dto.NCM is not null)
            model.NCMId = dto.NCM.Id;

        if (dto.CEST is not null)
            model.CestId = dto.CEST.Id;
        
        if (dto.SaleUnit is not null)
            model.SaleUnitId = dto.SaleUnit.Id;

        if (dto.PurchaseUnit is not null)
            model.PurchaseUnitId = dto.PurchaseUnit.Id;

        return model;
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
            BrandId = model.BrandId is not null ? model.BrandId.Value : Guid.Empty,
            SectionId = model.SectionId is not null ? model.SectionId.Value : Guid.Empty,
            GroupId = model.GroupId is not null ? model.GroupId.Value : Guid.Empty,
            SubgroupId = model.SubgroupId is not null ? model.SubgroupId.Value : Guid.Empty,
            SaleQuantity = model.SaleQuantity,
            PurchaseQuantity = model.PurchaseQuantity,
            HasStock = model.HasStock,
            IsFractioned = model.IsFractioned,
            HasScaleIntegration = model.HasScaleIntegration,
            HasPDVIntegration = model.HasPDVIntegration,
            MaxDiscount = model.MaxDiscount,
            CSTId = model.CSTId is not null ? model.CSTId.Value : Guid.Empty,
            TaxClassificationId = model.TaxClassificationId is not null ? model.TaxClassificationId.Value : Guid.Empty,
            NCMId = model.NCMId is not null ? model.NCMId.Value : Guid.Empty,
            CestId = model.CestId is not null ? model.CestId.Value : Guid.Empty,
            InactivationDate = model.InactivationDate,
            MinStock = model.MinStock,
            MaxStock = model.MaxStock,
            NetWeight = model.NetWeight,
            GrossWeight = model.GrossWeight,
            EANs = model.EANs != null ? model.EANs.ConvertAll(ean => EAN.ModelToDTO(ean)) : [],
            Image = model.Image
        };

        if (model.Brand is not null)
            dto.Brand = Brand.ModelToDTO(model.Brand);

        if (model.Section is not null)
            dto.Section = Section.ModelToDTO(model.Section);
        
        if (model.Group is not null)
            dto.Group = Group.ModelToDTO(model.Group);

        if (model.Subgroup is not null)
            dto.Subgroup = Subgroup.ModelToDTO(model.Subgroup);

        if (model.CST is not null)
            dto.CST = CST.ModelToDTO(model.CST);

        if (model.TaxClassification is not null)
            dto.TaxClassification = TaxClassification.ModelToDTO(model.TaxClassification);

        if (model.NCM is not null)
            dto.NCM = NCM.ModelToDTO(model.NCM);

        if (model.Cest is not null)
            dto.CEST = CEST.ModelToDTO(model.Cest);
        
        if (model.SaleUnit is not null)
            dto.SaleUnit = ProductUnit.ModelToDTO(model.SaleUnit);

        if (model.PurchaseUnit is not null)
            dto.PurchaseUnit = ProductUnit.ModelToDTO(model.PurchaseUnit);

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
        Image = dto.Image;
    }
}