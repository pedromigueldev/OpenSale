using System.ComponentModel.DataAnnotations;
using OpenSale.Model;

namespace OpenSale.DTO;

public class StockFlowsDTO : BaseDTO
{
    public DateTime? FlowDate { 
        get => field; 
        set => field = value?.ToUniversalTime();
    }

    [Required(ErrorMessage = "O campo 'Produto' é obrigatório.")]
    public Guid ProductId { get; set; }

    [Required(ErrorMessage = "O campo 'Estoque' é obrigatório.")]
    public Guid StockId { get; set; }

    [Required(ErrorMessage = "O campo 'Direção' é obrigatório.")]
    public FlowDirection Direction { get; set; }

    [Required(ErrorMessage = "O campo 'Quantidade' é obrigatório.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "A quantidade deve ser maior que zero.")]
    public decimal Quantity { get; set; }
    public string? Observation { get; set; }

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
                StockId = value.Id;
        }
    }

    public void SetFromDTO(StockFlowsDTO dto)
    {
        if (dto.StockLocation is not null)
            StockLocation = dto.StockLocation;
        if (dto.Product is not null)
            Product = dto.Product;
        if (dto.FlowDate is not null)
            FlowDate = dto.FlowDate;
        if (dto.Quantity > 0)
            Quantity = dto.Quantity;

        Direction = dto.Direction;
        Observation = dto.Observation ?? string.Empty;        
    }
}