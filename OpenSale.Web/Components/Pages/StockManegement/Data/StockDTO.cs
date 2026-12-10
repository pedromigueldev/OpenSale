using System.ComponentModel.DataAnnotations;

namespace OpenSale.Web.DTO;

public class StockDTO : BaseDTO
{
    [Required(ErrorMessage = "O campo 'Produto' é obrigatório.")]
    public Guid ProductId { get; set; }

    [Required(ErrorMessage = "O campo 'Local de Estoque' é obrigatório.")]
    public Guid StockLocationId { get; set; }

    [Required(ErrorMessage = "O campo 'Quantidade Atual' é obrigatório.")]
    [Range(0, double.MaxValue, ErrorMessage = "A quantidade atual não pode ser negativa.")]
    public decimal CurrentQuantity { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "O estoque mínimo não pode ser negativo.")]
    public decimal MinStock { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "O estoque máximo não pode ser negativo.")]
    public decimal MaxStock { get; set; }

    [Required(ErrorMessage = "O campo 'Data da Última Movimentação' é obrigatório.")]
    public DateTime LastFlowDate { get; set; }

    public virtual ProductDTO? Product
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                ProductId = value.Id;
        }
    }

    public virtual StockLocationDTO? StockLocation
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                StockLocationId = value.Id;
        }
    }

    public override bool Equals(object? obj) =>
        obj is StockDTO other &&
        ProductId == other.ProductId &&
        StockLocationId == other.StockLocationId;

    public override int GetHashCode() =>
        HashCode.Combine(ProductId, StockLocationId);
}
