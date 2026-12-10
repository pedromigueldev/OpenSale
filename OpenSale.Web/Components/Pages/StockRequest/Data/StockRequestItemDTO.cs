using System.ComponentModel.DataAnnotations;

namespace OpenSale.Web.DTO;

public class StockRequestItemDTO
{
    [Required(ErrorMessage = "O campo 'Produto' é obrigatório.")]
    public Guid ProductId { get; set; }
    public ProductDTO? Product
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                ProductId = value.Id;
        }
    }

    [Required(ErrorMessage = "O campo 'Quantidade' é obrigatório.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "A quantidade deve ser maior que zero.")]
    public decimal Quantity { get; set; }
}
