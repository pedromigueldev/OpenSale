using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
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
    [ForeignKey("Tributacao")] public Guid? TributacaoId { get; set; }
    public virtual List<EAN> EANs { get; set; } = [];
    public List<ProductPrice> Prices { get; set; } = [];
    public List<ProductSupplier> Suppliers { get; set; } = [];
    public virtual Similar? Similar { get; set; }
    [ForeignKey("Similar")] public Guid? SimilarId { get; set; }
    public virtual Brand Brand
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                BrandId = value.Id;
        }
    } = null!;

    public virtual Section Section
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                SectionId = value.Id;
        }
    } = null!;

    public virtual Group Group
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                GroupId = value.Id;
        }
    } = null!;

    public virtual Subgroup Subgroup
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                SubgroupId = value.Id;
        }
    } = null!;

    public virtual CST CST
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                CSTId = value.Id;
        }
    } = null!;

    public virtual TaxClassification TaxClassification
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                TaxClassificationId = value.Id;
        }
    } = null!;

    public Tributacao? Tributacao
    {
        get;
        set
        {
            field = value;
            if (value is not null)
                TributacaoId = value.Id;
        } 
    }

    public string? NCMCodigo { get; set; }
    public int? NCMExcecao { get; set; }
    [ForeignKey(nameof(NCMCodigo) + "," + nameof(NCMExcecao))]
    public virtual NCM NCM
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                NCMId = value.Id;
        }
    } = null!;

    public virtual CEST Cest
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                CestId = value.Id;
        }
    } = null!;

    public ProductUnit SaleUnit
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                SaleUnitId = value.Id;
        }
    } = null!;

    public ProductUnit PurchaseUnit
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                PurchaseUnitId = value.Id;
        }
    } = null!;

    public void SetFromEditDto(ProductBatchAlteringDTO dto)
    {
        if (dto.EANFactor > 0)
        {
            foreach (var item in EANs) item.Factor = dto.EANFactor;
        }

       if (dto.Prices != null)
        {
            foreach (var item in Prices)
            {
                var existing = dto.Prices.Find(p => p.StoreId == item.StoreId);
                if (existing != null)
                {
                    if (existing.Cost > 0)
                        item.Cost = existing.Cost;

                    if (existing.Markup > 0)
                        item.Markup = existing.Markup;
                    if (existing.Markup2 > 0)
                        item.Markup2 = existing.Markup2;
                    if (existing.Markup3 > 0)
                        item.Markup3 = existing.Markup3;

                    if (existing.MinQuantitySale2 > 0)
                        item.MinQuantitySale2 = existing.MinQuantitySale2;
                    if (existing.MinQuantitySale3 > 0)
                        item.MinQuantitySale3 = existing.MinQuantitySale3;

                    if (existing.SalePrice > 0)
                        item.SalePrice = existing.SalePrice;
                    if (existing.SalePrice2 > 0)
                        item.SalePrice2 = existing.SalePrice2;
                    if (existing.SalePrice3 > 0)
                        item.SalePrice3 = existing.SalePrice3;

                    if (existing.OfferPrice > 0)
                        item.OfferPrice = existing.OfferPrice;
                    if (existing.OfferPrice2 > 0)
                        item.OfferPrice2 = existing.OfferPrice2;
                    if (existing.OfferPrice3 > 0)
                        item.OfferPrice3 = existing.OfferPrice3;

                }
                else
                {
                    if (existing?.Markup > 0)
                        Prices.Add(new ProductPrice
                        {
                            StoreId = item.StoreId,
                            Markup = existing.Markup,
                        });
                }
            }
        }

        if (dto.hasState1.HasValue)
            HasStock = dto.HasStock;

        if (dto.hasState2.HasValue)
            IsFractioned = dto.IsFractioned;

        if (dto.hasState3.HasValue)
            HasScaleIntegration = dto.HasScaleIntegration;

        if (dto.hasState4.HasValue)
            HasPDVIntegration = dto.HasPDVIntegration;

        if (dto.MinStock.HasValue)
            MinStock = dto.MinStock.Value;

        if (dto.MaxStock.HasValue)
            MaxStock = dto.MaxStock.Value;

        if (dto.SaleQuantity.HasValue)
            SaleQuantity = dto.SaleQuantity.Value;

        if (dto.PurchaseQuantity.HasValue)
            PurchaseQuantity = dto.PurchaseQuantity.Value;

        if (dto.NetWeight.HasValue)
            NetWeight = dto.NetWeight.Value;

        if (dto.GrossWeight.HasValue)
            GrossWeight = dto.GrossWeight.Value;

        if (dto.MaxDiscount.HasValue)
            MaxDiscount = dto.MaxDiscount.Value;

        if (dto.InactivationDate.HasValue)
            InactivationDate = dto.InactivationDate.Value;

        if (dto.Description is not null)
            Description = dto.Description;

        if (dto.DescriptionReduced is not null)
            DescriptionReduced = dto.DescriptionReduced;

        // Foreign keys – update only when the corresponding navigation property is provided
        if (dto.Brand != null)
            BrandId = dto.Brand.Id;

        if (dto.Section != null)
            SectionId = dto.Section.Id;

        if (dto.Group != null)
            GroupId = dto.Group.Id;

        if (dto.Subgroup != null)
            SubgroupId = dto.Subgroup.Id;

        if (dto.CST != null)
            CSTId = dto.CST.Id;

        if (dto.TaxClassification != null)
            TaxClassificationId = dto.TaxClassification.Id;

        if (dto.Tributacao != null)
            TributacaoId = dto.Tributacao.Id;

        if (dto.NCM != null)
            NCMId = dto.NCM.Id;

        if (dto.CEST != null)
            CestId = dto.CEST.Id;

        if (dto.SaleUnit != null)
            SaleUnitId = dto.SaleUnit.Id;

        if (dto.PurchaseUnit != null)
            PurchaseUnitId = dto.PurchaseUnit.Id;
    }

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
            Image = dto.Image,
            Prices = dto.Prices is not null ? dto.Prices.ConvertAll(eanDto => ProductPrice.DTOToModel(eanDto)) : [],
            Suppliers = dto.Suppliers is not null ? dto.Suppliers.ConvertAll(eanDto => ProductSupplier.DTOToModel(eanDto)) : [],
            BrandId = dto.Brand?.Id,
            SectionId = dto.Section?.Id,
            GroupId = dto.Group?.Id,
            SubgroupId = dto.Subgroup?.Id,
            // CSTId = dto.CST?.Id,
            TaxClassificationId = dto.TaxClassification?.Id,
            TributacaoId = dto.Tributacao?.Id,
            NCMId = dto.NCM?.Id,
            CestId = dto.CEST?.Id,
            SaleUnitId = dto.SaleUnit?.Id,
            PurchaseUnitId = dto.PurchaseUnit?.Id,
            SimilarId = dto.SimilarId
        };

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
            Image = model.Image,
            EANs = model.EANs != null ? model.EANs.ConvertAll(ean => EAN.ModelToDTO(ean)) : [],
            Prices = model.Prices is not null ? model.Prices.ConvertAll(eanDto => ProductPrice.ShallowModelToDTO(eanDto)) : [],
            Suppliers = model.Suppliers is not null ? model.Suppliers.ConvertAll(eanDto => ProductSupplier.ModelToDTO(eanDto)) : [],
            Brand = model.Brand is not null ? Brand.ModelToDTO(model.Brand) : null,
            Section = model.Section is not null ? Section.ModelToDTO(model.Section) : null,
            Group = model.Group is not null ? Group.ModelToDTO(model.Group) : null,
            Subgroup = model.Subgroup is not null ? Subgroup.ModelToDTO(model.Subgroup) : null,
            // CST = model.CST is not null ? CST.ModelToDTO(model.CST) : null,
            TaxClassification = TaxClassification.ModelToDTO(model.TaxClassification),
            Tributacao = model.Tributacao?.ModelToDTO(),
            NCM = model.NCM is not null ? NCM.ModelToDTO(model.NCM) : null,
            CEST = model.Cest is not null ? CEST.ModelToDTO(model.Cest) : null,
            SaleUnit = model.SaleUnit is not null ? ProductUnit.ModelToDTO(model.SaleUnit) : null,
            PurchaseUnit = model.PurchaseUnit is not null ? ProductUnit.ModelToDTO(model.PurchaseUnit) : null,
            SimilarId = model.SimilarId,
            Similar = model.Similar is not null ? Similar.ModelToDTO(model.Similar) : null
        };

        return dto;
    }

    public static ProductDTO ShallowModelToDTO(Product? model)
    {
        if (model is null)
            return new ();
            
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
            Image = model.Image,
            // EANs = model.EANs != null ? model.EANs.ConvertAll(ean => EAN.ModelToDTO(ean)) : [],
            // Prices = model.Prices is not null ? model.Prices.ConvertAll(eanDto => ProductPrice.ShallowModelToDTO(eanDto)) : [],
            // Suppliers = model.Suppliers is not null ? model.Suppliers.ConvertAll(eanDto => ProductSupplier.ModelToDTO(eanDto)) : [],
            BrandId = model.Brand?.Id ?? new(),
            SectionId = model.Section?.Id ?? new(),
            GroupId = model.Group?.Id ?? new(),
            SubgroupId = model.Subgroup?.Id ?? new(),
            // CSTId = model.CST?.Id ?? new(),
            TaxClassificationId = model.TaxClassification?.Id ?? new(),
            TributacaoId = model.Tributacao?.Id ?? new(),
            NCMId = model.NCM?.Id ?? new(),
            CestId = model.Cest?.Id ?? new(),
            SaleUnitId = model.SaleUnit?.Id ?? new(),
            PurchaseUnitId = model.PurchaseUnit?.Id ?? new(),
            SimilarId = model.SimilarId
        };

        return dto;


    }

    public void SetFromDTO(ProductDTO dto)
    {
        Suppliers.RemoveAll(s =>
            !dto.Suppliers.Any(d => d.Id == s.Id));
        EANs.RemoveAll(s =>
            !dto.EANs.Any(d => d.Id == s.Id));
        Prices.RemoveAll(s =>
            !dto.Prices.Any(d => d.Id == s.Id));

        // Update existing + add new
        foreach (var dtoA in dto.Suppliers)
        {
            var existing = Suppliers.FirstOrDefault(s => s.Id == dtoA.Id);

            if (existing != null)
                existing.SetFromDTO(dtoA);
            else
                Suppliers.Add(ProductSupplier.DTOToModel(dtoA));
        }

        foreach (var dtoA in dto.EANs)
        {
            var existing = EANs.FirstOrDefault(s => s.Id == dtoA.Id);

            if (existing != null)
                existing.SetFromDTO(dtoA);
            else
                EANs.Add(EAN.DTOToModel(dtoA));
        }

        foreach (var dtoA in dto.Prices)
        {
            var existing = Prices.FirstOrDefault(s => s.Id == dtoA.Id);

            if (existing != null)
                existing.SetFromDTO(dtoA);
            else
                Prices.Add(ProductPrice.DTOToModel(dtoA));
        }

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


        if (dto.Brand != null && dto.Brand.Id != Guid.Empty)
            BrandId = dto.Brand.Id;

        if (dto.Section != null && dto.Section.Id != Guid.Empty)
            SectionId = dto.Section.Id;

        if (dto.Group != null && dto.Group.Id != Guid.Empty)
            GroupId = dto.Group.Id;

        if (dto.Subgroup != null && dto.Subgroup.Id != Guid.Empty)
            SubgroupId = dto.Subgroup.Id;

        // if (dto.CST != null && dto.CST.Id != Guid.Empty)
        //     CSTId = dto.CST.Id;

        if (dto.TaxClassification != null && dto.TaxClassification.Id != Guid.Empty)
            TaxClassificationId = dto.TaxClassification.Id;
        
        if (dto.Tributacao != null && dto.Tributacao.Id != Guid.Empty)
            TributacaoId = dto.Tributacao.Id;

        if (dto.NCM != null && dto.NCM.Id != Guid.Empty)
            NCMId = dto.NCM.Id;

        if (dto.CEST != null && dto.CEST.Id != Guid.Empty)
            CestId = dto.CEST.Id;

        if (dto.SaleUnit != null && dto.SaleUnit.Id != Guid.Empty)
            SaleUnitId = dto.SaleUnit.Id;

        if (dto.PurchaseUnit != null && dto.PurchaseUnit.Id != Guid.Empty)
            PurchaseUnitId = dto.PurchaseUnit.Id;

        SimilarId = dto.SimilarId;
    }
}