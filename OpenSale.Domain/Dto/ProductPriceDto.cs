using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record ProductPriceDto(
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
);

public static partial class ModelMapper
{
    public static Result<ProductPrice, List<ValidationResult>> ToDomain(this ProductPriceDto self)
    {
        return ProductPrice.Create(
            self.ProductPriceId,
            self.StoreId,
            self.ProductId,
            self.Cost,
            self.Markup,
            self.OfferPrice,
            self.SalePrice,
            self.Markup2,
            self.OfferPrice2,
            self.SalePrice2,
            self.MinQuantitySale2,
            self.Markup3,
            self.OfferPrice3,
            self.SalePrice3,
            self.MinQuantitySale3);
    }

    public static ProductPriceDto ToDto(this ProductPrice self) => new(
        self.ProductPriceId,
        self.StoreId,
        self.ProductId,
        self.Cost,
        self.Markup,
        self.OfferPrice,
        self.SalePrice,
        self.Markup2,
        self.OfferPrice2,
        self.SalePrice2,
        self.MinQuantitySale2,
        self.Markup3,
        self.OfferPrice3,
        self.SalePrice3,
        self.MinQuantitySale3);
}
