using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using OpenSale.Domain.Model;
using SmartCtor.Attribute;
using SmartCtor.Monadics;

namespace OpenSale.Domain.Dto;

[SmartCtor]
public partial record StockDto(
    int StockId,

    [Range(1, int.MaxValue, ErrorMessage = "O campo 'Produto' é obrigatório.")]
    int ProductId,

    [Range(1, int.MaxValue, ErrorMessage = "O campo 'Local de Estoque' é obrigatório.")]
    int StockLocationId,

    [Range(0, double.MaxValue, ErrorMessage = "A quantidade atual não pode ser negativa.")]
    decimal CurrentQuantity,

    [Range(0, double.MaxValue, ErrorMessage = "O estoque mínimo não pode ser negativo.")]
    decimal MinStock,

    [Range(0, double.MaxValue, ErrorMessage = "O estoque máximo não pode ser negativo.")]
    [GreaterThanOrEqualTo(nameof(MinStock), ErrorMessage = "O estoque máximo não pode ser menor que o estoque mínimo.")]
    decimal MaxStock,

    DateTime LastFlowDate
);

public static partial class ModelMapper
{
    public static Result<Stock, List<ValidationResult>> ToDomain(this StockDto self)
    {
        return Stock.Create(
            self.StockId,
            self.ProductId,
            self.StockLocationId,
            self.CurrentQuantity,
            self.MinStock,
            self.MaxStock,
            self.LastFlowDate);
    }

    public static StockDto ToDto(this Stock self) => new(
        self.StockId,
        self.ProductId,
        self.StockLocationId,
        self.CurrentQuantity,
        self.MinStock,
        self.MaxStock,
        self.LastFlowDate);
}
