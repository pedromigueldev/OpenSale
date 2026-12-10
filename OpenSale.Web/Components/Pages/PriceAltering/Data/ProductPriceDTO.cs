using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Components.Pages.Store.Data;
using OpenSale.Web.Interfaces;

namespace OpenSale.Web.DTO;

public class ProductPriceDTO : BaseDTO, IValidatableObject
{
    public bool IsEmpty()
    {
        bool hasValidPriceSet1 = Cost > 0 && Markup > 0 && SalePrice > 0;
        bool hasValidPriceSet2 = Cost > 0 && Markup2 > 0 && SalePrice2 > 0;
        bool hasValidPriceSet3 = Cost > 0 && Markup3 > 0 && SalePrice3 > 0;

        if (hasValidPriceSet1 || hasValidPriceSet2 || hasValidPriceSet3)
            return false;

        bool storeIdEmpty = StoreId == Guid.Empty;
        bool productIdEmpty = ProductId == Guid.Empty;

        bool productNull = Product == null;
        bool storeNull = Store == null;

        return storeIdEmpty &&
               productIdEmpty &&
               productNull &&
               storeNull;
    }
    
    [Required(ErrorMessage = "O campo 'Loja' é obrigatório.")]
    public Guid StoreId { get; set; }

    [Required(ErrorMessage = "O campo 'Produto' é obrigatório.")]
    public Guid ProductId { get; set; }

    [Required(ErrorMessage = "O campo 'Custo' é obrigatório.")]
    [Range(0, double.MaxValue, ErrorMessage = "O custo deve ser maior ou igual a 0.")]
    public decimal Cost { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "O markup deve ser maior ou igual a 0.")]
    public decimal Markup { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "O preço de oferta deve ser maior ou igual a 0.")]
    public decimal OfferPrice { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "O preço de venda deve ser maior ou igual a 0.")]
    public decimal SalePrice { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Markup2 { get; set; }

    [Range(0, double.MaxValue)]
    public decimal OfferPrice2 { get; set; }

    [Range(0, double.MaxValue)]
    public decimal SalePrice2 { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "A quantidade mínima deve ser maior ou igual a 0.")]
    public decimal MinQuantitySale2 { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Markup3 { get; set; }

    [Range(0, double.MaxValue)]
    public decimal OfferPrice3 { get; set; }

    [Range(0, double.MaxValue)]
    public decimal SalePrice3 { get; set; }

    [Range(0, double.MaxValue)]
    public decimal MinQuantitySale3 { get; set; }
    public IProduct? Product
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                ProductId = value.Id;
        }
    }
    public StoreDTO? Store
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                StoreId = value.Id;
        }
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
       return Validation(this);
    }

    public static IEnumerable<ValidationResult> Validation (ProductPriceDTO dto)
    {
        if (dto.SalePrice > 0 && dto.SalePrice < dto.Cost)
        {
            yield return new ValidationResult(
                "O preço de venda não pode ser menor que o custo.",
                [nameof(dto.SalePrice)]
            );
        }

        if (dto.MinQuantitySale2 > 0 && dto.SalePrice2 <= 0)
        {
            yield return new ValidationResult(
                "Informe o preço de venda 2 quando houver quantidade mínima 2.",
                [nameof(dto.SalePrice2)]
            );
        }

        if (dto.MinQuantitySale3 > 0 && dto.SalePrice3 <= 0)
        {
            yield return new ValidationResult(
                "Informe o preço de venda 3 quando houver quantidade mínima 3.",
                [nameof(dto.SalePrice3)]
            );
        }
    }

    public void SetFromDTO(ProductPriceDTO dto)
    {
        StoreId = dto.StoreId;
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

    public override bool Equals(object? obj)
    {
        if (obj is not ProductPriceDTO other)
            return false;

        return Cost == other.Cost &&
               Markup == other.Markup &&
               OfferPrice == other.OfferPrice &&
               SalePrice == other.SalePrice &&
               Markup2 == other.Markup2 &&
               OfferPrice2 == other.OfferPrice2 &&
               SalePrice2 == other.SalePrice2 &&
               MinQuantitySale2 == other.MinQuantitySale2 &&
               Markup3 == other.Markup3 &&
               OfferPrice3 == other.OfferPrice3 &&
               SalePrice3 == other.SalePrice3 &&
               MinQuantitySale3 == other.MinQuantitySale3;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(
            Cost, Markup, OfferPrice, SalePrice,
            HashCode.Combine(Markup2, OfferPrice2, SalePrice2, MinQuantitySale2),
            HashCode.Combine(Markup3, OfferPrice3, SalePrice3, MinQuantitySale3)
        );
    }
}
