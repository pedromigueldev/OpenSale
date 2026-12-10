using System.ComponentModel.DataAnnotations;

namespace OpenSale.Web.DTO;

public record ProductApiGetPriceDTO(
    Guid Id,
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
    extension (ProductApiGetPriceDTO api)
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

    extension (ProductPriceDTO domain)
    {
        public ProductApiGetPriceDTO ToApiDTO ()
        {
            var prod = new ProductApiGetPriceDTO (
                Id: domain.Id,
                StoreId: domain.StoreId,

                Cost: domain.Cost,
                Markup: domain.Markup,
                OfferPrice: domain.OfferPrice,
                SalePrice: domain.SalePrice,

                Markup2: domain.Markup2,
                OfferPrice2: domain.OfferPrice2,
                SalePrice2: domain.SalePrice2,
                MinQuantitySale2: domain.MinQuantitySale2,

                Markup3: domain.Markup3,
                OfferPrice3: domain.OfferPrice3,
                SalePrice3: domain.SalePrice3,
                MinQuantitySale3: domain.MinQuantitySale3
            );


            return prod;
        }
    }
}