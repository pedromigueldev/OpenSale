using System.ComponentModel.DataAnnotations;

namespace OpenSale.Web.DTO;

public record ProductApiPutPriceDTO(
    [Required]
    Guid Id,
    [Required]
    Guid StoreId,
    decimal Cost,
    decimal Markup,
    decimal OfferPrice,
    decimal SalePrice,
    decimal Markup2,
    decimal OfferPrice2,
    decimal SalePrice2,
    decimal MinQuantitySale2,
    decimal Markup3,
    decimal OfferPrice3,
    decimal SalePrice3,
    decimal MinQuantitySale3
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        return ProductPriceDTO.Validation(this.ToDomainDTO());
    }
}


public partial class ApiMapper
{
    extension (ProductApiPutPriceDTO api)
    {
        public ProductPriceDTO ToDomainDTO ()
        {
            return new ProductPriceDTO()
            {
                StoreId = api.StoreId,

                Cost = api.Cost,
                Markup = api.Markup,
                OfferPrice = api.OfferPrice,
                SalePrice = api.SalePrice,

                Markup2 = api.Markup2,
                OfferPrice2 = api.OfferPrice2,
                SalePrice2 = api.SalePrice2,
                MinQuantitySale2 = api.MinQuantitySale2,

                Markup3 = api.Markup3,
                OfferPrice3 = api.OfferPrice3,
                SalePrice3 = api.SalePrice3,
                MinQuantitySale3 = api.MinQuantitySale3
            };
        }
    }
}