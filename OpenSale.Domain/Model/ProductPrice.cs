using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record ProductPrice(
    [property: Key]
    int ProductPriceId,

    [Range(1, int.MaxValue, ErrorMessage = "O campo 'Loja' é obrigatório.")]
    int StoreId,

    int ProductId,

    [Range(0, double.MaxValue, ErrorMessage = "O custo deve ser maior ou igual a 0.")]
    decimal Cost,

    [Range(0, double.MaxValue, ErrorMessage = "O markup deve ser maior ou igual a 0.")]
    decimal Markup,

    [Range(0, double.MaxValue, ErrorMessage = "O preço de oferta deve ser maior ou igual a 0.")]
    decimal OfferPrice,

    [Range(0, double.MaxValue, ErrorMessage = "O preço de venda deve ser maior ou igual a 0.")]
    [GreaterThanOrEqualTo(nameof(Cost), ErrorMessage = "O preço de venda não pode ser menor que o custo.")]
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

    [Range(0, double.MaxValue, ErrorMessage = "A quantidade mínima deve ser maior ou igual a 0.")]
    decimal MinQuantitySale3
) : BaseModel;
