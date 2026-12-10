using System.ComponentModel.DataAnnotations;

namespace OpenSale.Web.DTO;

public record ProductApiPriceDTO(
    [Required(ErrorMessage = "O campo 'Loja' é obrigatório.")]
    Guid StoreId,

    [Required(ErrorMessage = "O campo 'Custo' é obrigatório.")]
    [Range(0, double.MaxValue, ErrorMessage = "O custo deve ser maior ou igual a 0.")]
    decimal Cost,

    [Range(0, double.MaxValue, ErrorMessage = "O markup deve ser maior ou igual a 0.")]
    decimal Markup,

    [Range(0, double.MaxValue, ErrorMessage = "O preço de oferta deve ser maior ou igual a 0.")]
    decimal OfferPrice,

    [Range(0, double.MaxValue, ErrorMessage = "O preço de venda deve ser maior ou igual a 0.")]
    decimal SalePrice,

    [Range(0, double.MaxValue)]
    decimal Markup2,

    [Range(0, double.MaxValue)]
    decimal OfferPrice2,

    [Range(0, double.MaxValue)]
    decimal SalePrice2,

    [Range(0, double.MaxValue, ErrorMessage = "A quantidade mínima deve ser maior ou igual a 0.")]
    decimal MinQuantitySale2,

    [Range(0, double.MaxValue)]
    decimal Markup3,

    [Range(0, double.MaxValue)]
    decimal OfferPrice3,

    [Range(0, double.MaxValue)]
    decimal SalePrice3,

    [Range(0, double.MaxValue)]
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
    extension (ProductApiPriceDTO api)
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