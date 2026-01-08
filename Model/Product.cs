using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using OpenSale.DTO;

namespace OpenSale.Model;

public class Product : BaseModel, IBaseModel<ProductDTO, Product>
{
    public string Description { get; set; } = String.Empty;
    public string DescriptionReduced { get; set; } = String.Empty;
    public decimal SaleQuantity { get; set; }
    public decimal PurchaseQuantity { get; set; }
    public bool HasStock { get; set; }
    public bool IsFractioned { get; set; }
    public bool HasScaleIntegration { get; set; }
    public bool HasPDVIntegration { get; set; }
    public decimal MaxDiscount { get; set; }
    public DateTime InactivationDate { get; set; }
    public decimal MinStock { get; set; }
    public decimal MaxStock { get; set; }
    public decimal NetWeight { get; set; }
    public decimal GrossWeight { get; set; }
    public byte[] Image { get; set; } = [];

    [ForeignKey("Brand")] public Guid? BrandId { get; set; }
    [ForeignKey("Section")] public Guid? SectionId { get; set; }
    [ForeignKey("Group")] public Guid? GroupId { get; set; }
    [ForeignKey("Subgroup")] public Guid? SubgroupId { get; set; }    
    [ForeignKey("CST")] public Guid? CSTId { get; set; }
    [ForeignKey("TaxClassification")] public Guid? TaxClassificationId { get; set; }
    [ForeignKey("NCM")] public Guid? NCMId { get; set; }
    [ForeignKey("Cest")] public Guid? CestId { get; set; }
    [ForeignKey("SaleUnit")] public Guid? SaleUnitId { get; set; }
    [ForeignKey("PurchaseUnit")] public Guid? PurchaseUnitId { get; set; }

    //Lazy load ---------------------------------
    public virtual List<EAN> EANs { get; set; } = [];
    public virtual Brand Brand { get; set; } = null!;
    public virtual Section Section { get; set; } = null!;
    public virtual Group Group { get; set; } = null!;
    public virtual Subgroup Subgroup { get; set; } = null!;
    public virtual CST CST { get; set; } = null!;
    public virtual TaxClassification TaxClassification { get; set; } = null!;
    public virtual NCM NCM { get; set; } = null!;
    public virtual CEST Cest { get; set; } = null!;
    public ProductUnit SaleUnit { get; set; } = null!;
    public ProductUnit PurchaseUnit { get; set; } = null!;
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
            SaleQuantity = model.SaleQuantity,
            PurchaseQuantity = model.PurchaseQuantity,
            HasStock = model.HasStock,
            IsFractioned = model.IsFractioned,
            HasScaleIntegration = model.HasScaleIntegration,
            HasPDVIntegration = model.HasPDVIntegration,
            MaxDiscount = model.MaxDiscount,
            InactivationDate = model.InactivationDate,
            MinStock = model.MinStock,
            MaxStock = model.MaxStock,
            NetWeight = model.NetWeight,
            GrossWeight = model.GrossWeight,
            EANs = model.EANs != null ? model.EANs.ConvertAll(ean => EAN.ModelToDTO(ean)) : [],
            Image = model.Image
        };

        if (model.Brand is not null)
        {
            dto.BrandId = model.Brand.Id;
            dto.Brand = Brand.ModelToDTO(model.Brand);
        }

        if (model.Section is not null)
        {
            dto.SectionId = model.Section.Id;
            dto.Section = Section.ModelToDTO(model.Section);
        }
        
        if (model.Group is not null)
        {
            dto.GroupId = model.Group.Id;
            dto.Group = Group.ModelToDTO(model.Group);
        }

        if (model.Subgroup is not null)
        {
            dto.SubgroupId = model.Subgroup.Id;
            dto.Subgroup = Subgroup.ModelToDTO(model.Subgroup);
        }

        if (model.CST is not null)
        {
            dto.CSTId = model.CST.Id;
            dto.CST = CST.ModelToDTO(model.CST);
        }

        if (model.TaxClassification is not null)
        {
            dto.TaxClassificationId = model.TaxClassification.Id;
            dto.TaxClassification = TaxClassification.ModelToDTO(model.TaxClassification);
        }

        if (model.NCM is not null)
        {
            dto.NCMId = model.NCM.Id;
            dto.NCM = NCM.ModelToDTO(model.NCM);
        }

        if (model.Cest is not null)
        {
            dto.CestId = model.Cest.Id;
            dto.CEST = CEST.ModelToDTO(model.Cest);
        }
        
        if (model.SaleUnit is not null)
        {
            dto.SaleUnitId = model.SaleUnit.Id;
            dto.SaleUnit = ProductUnit.ModelToDTO(model.SaleUnit);
        }

        if (model.PurchaseUnit is not null)
        {
            dto.PurchaseUnitId = model.PurchaseUnit.Id;
            dto.PurchaseUnit = ProductUnit.ModelToDTO(model.PurchaseUnit);
        }

        return dto;
    }

    public void SetFromDTO(ProductDTO dto)
    {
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

        if (dto.Brand is not null)
        {
            BrandId = dto.Brand.Id;
            Brand = Brand.DTOToModel(dto.Brand);
        }

        if (dto.Section is not null)
        {
            SectionId = dto.Section.Id;
            Section = Section.DTOToModel(dto.Section);
        }
        
        if (dto.Group is not null)
        {
            GroupId = dto.Group.Id;
            Group = Group.DTOToModel(dto.Group);
        }

        if (dto.Subgroup is not null)
        {
            SubgroupId = dto.Subgroup.Id;
            Subgroup = Subgroup.DTOToModel(dto.Subgroup);
        }

        if (dto.CST is not null)
        {
            CSTId = dto.CST.Id;
            CST = CST.DTOToModel(dto.CST);
        }

        if (dto.TaxClassification is not null)
        {
            TaxClassificationId = dto.TaxClassification.Id;
            TaxClassification = TaxClassification.DTOToModel(dto.TaxClassification);
        }

        if (dto.NCM is not null)
        {
            NCMId = dto.NCM.Id;
            NCM = NCM.DTOToModel(dto.NCM);
        }

        if (dto.CEST is not null)
        {
            CestId = dto.CEST.Id;
            Cest = CEST.DTOToModel(dto.CEST);
        }
        
        if (dto.SaleUnit is not null)
        {
            SaleUnitId = dto.SaleUnit.Id;
            SaleUnit = ProductUnit.DTOToModel(dto.SaleUnit);
        }

        if (dto.PurchaseUnit is not null)
        {
            PurchaseUnitId = dto.PurchaseUnit.Id;
            PurchaseUnit = ProductUnit.DTOToModel(dto.PurchaseUnit);
        }
    }
}