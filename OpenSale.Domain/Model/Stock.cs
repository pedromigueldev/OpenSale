using System.ComponentModel.DataAnnotations;
using OpenSale.Domain.Attributes;
using SmartCtor.Attribute;

namespace OpenSale.Domain.Model;

[SmartCtor]
public partial record Stock(
    [property: Key]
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
) : BaseModel;
