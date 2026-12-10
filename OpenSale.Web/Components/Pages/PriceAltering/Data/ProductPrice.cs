using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.Web.Components.Pages.Store.Data;
using OpenSale.Web.DTO;

namespace OpenSale.Web.Model;

public class ProductPrice : BaseModel, IBaseModel<ProductPriceDTO, ProductPrice>
{
    [ForeignKey("Store")]
    public Guid StoreId { get; set; }
    public virtual Store Store { get; set; } = null!;

    [ForeignKey("Product")]
    public Guid ProductId { get; set; }
    public virtual Product Product { get; set; } = null!;

    public decimal Cost { get; set; } = 0;
    public decimal Markup { get; set; }  = 0;
    public decimal OfferPrice { get; set; }  = 0;
    public decimal SalePrice { get; set; }  = 0;

    public decimal Markup2 { get; set; }  = 0;
    public decimal OfferPrice2 { get; set; }  = 0;
    public decimal SalePrice2 { get; set; }  = 0;
    public decimal MinQuantitySale2 { get; set; }  = 0;

    public decimal Markup3 { get; set; }  = 0;
    public decimal OfferPrice3 { get; set; }  = 0;
    public decimal SalePrice3 { get; set; }  = 0;
    public decimal MinQuantitySale3 { get; set; }  = 0;

    /* ===============================
       DTO -> MODEL
       =============================== */
    public static ProductPrice DTOToModel(ProductPriceDTO dto)
    {
        return new ProductPrice
        {
            Id = dto.Id,
            ShortId = dto.ShortId,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,

            StoreId = dto.StoreId,
            ProductId = dto.ProductId,

            Cost = dto.Cost,
            Markup = dto.Markup,
            OfferPrice = dto.OfferPrice,
            SalePrice = dto.SalePrice,

            Markup2 = dto.Markup2,
            OfferPrice2 = dto.OfferPrice2,
            SalePrice2 = dto.SalePrice2,
            MinQuantitySale2 = dto.MinQuantitySale2,

            Markup3 = dto.Markup3,
            OfferPrice3 = dto.OfferPrice3,
            SalePrice3 = dto.SalePrice3,
            MinQuantitySale3 = dto.MinQuantitySale3
        };
    }

    /* ===============================
       MODEL -> DTO
       =============================== */
    public static ProductPriceDTO ModelToDTO(ProductPrice model)
    {
        return new ProductPriceDTO
        {
            Id = model.Id,
            ShortId = model.ShortId,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,

            StoreId = model.StoreId,
            ProductId = model.ProductId,

            Cost = model.Cost,
            Markup = model.Markup,
            OfferPrice = model.OfferPrice,
            SalePrice = model.SalePrice,

            Markup2 = model.Markup2,
            OfferPrice2 = model.OfferPrice2,
            SalePrice2 = model.SalePrice2,
            MinQuantitySale2 = model.MinQuantitySale2,

            Markup3 = model.Markup3,
            OfferPrice3 = model.OfferPrice3,
            SalePrice3 = model.SalePrice3,
            MinQuantitySale3 = model.MinQuantitySale3,

            Product = model.Product is not null
                ? Product.ModelToDTO(model.Product)
                : null,

            Store = model.Store is not null
                ? Store.ModelToDTO(model.Store)
                : null
        };
    }

    public static ProductPriceDTO ShallowModelToDTO(ProductPrice model)
    {
        return new ProductPriceDTO
        {
            Id = model.Id,
            ShortId = model.ShortId,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,

            StoreId = model.StoreId,
            ProductId = model.ProductId,

            Cost = model.Cost,
            Markup = model.Markup,
            OfferPrice = model.OfferPrice,
            SalePrice = model.SalePrice,

            Markup2 = model.Markup2,
            OfferPrice2 = model.OfferPrice2,
            SalePrice2 = model.SalePrice2,
            MinQuantitySale2 = model.MinQuantitySale2,

            Markup3 = model.Markup3,
            OfferPrice3 = model.OfferPrice3,
            SalePrice3 = model.SalePrice3,
            MinQuantitySale3 = model.MinQuantitySale3,
            Store = Store.ModelToDTO(model.Store)
        };
    }

    /* ===============================
       UPDATE FROM DTO
       =============================== */
    public void SetFromDTO(ProductPriceDTO dto)
    {
        if(dto.StoreId != Guid.Empty)
            StoreId = dto.StoreId;
            
        if(dto.ProductId != Guid.Empty)
            ProductId = dto.ProductId;

        Cost = dto.Cost;
        Markup = dto.Markup;
        OfferPrice = dto.OfferPrice;
        SalePrice = dto.SalePrice;

        Markup2 = dto.Markup2;
        OfferPrice2 = dto.OfferPrice2;
        SalePrice2 = dto.SalePrice2;
        MinQuantitySale2 = dto.MinQuantitySale2;

        Markup3 = dto.Markup3;
        OfferPrice3 = dto.OfferPrice3;
        SalePrice3 = dto.SalePrice3;
        MinQuantitySale3 = dto.MinQuantitySale3;
    }
}
