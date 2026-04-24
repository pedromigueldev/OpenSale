using System.ComponentModel.DataAnnotations;
using OpenSale.Model;

namespace OpenSale.DTO;

public class StockFlowsDTO : BaseDTO
{
    [Required(ErrorMessage = "O campo 'Produto' é obrigatório.")]
    public Guid ProductId { get; set; }

    [Required(ErrorMessage = "O campo 'Local de Estoque' é obrigatório.")]
    public Guid StockLocationId { get; set; }

    [Required(ErrorMessage = "O campo 'Data do Movimento' é obrigatório.")]
    public DateTime? FlowDate { get; set; } = DateTime.UtcNow;

    [Required(ErrorMessage = "O campo 'Quantidade' é obrigatório.")]
    public decimal Quantity { get; set; }

    [Required(ErrorMessage = "O campo 'Tipo de Movimento' é obrigatório.")]
    public FlowKind FlowKind { get; set; }

    [Required(ErrorMessage = "O campo 'Usuário' é obrigatório.")]
    public string UserId { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "O campo 'Documento' deve ter no máximo 200 caracteres.")]
    public string? Doc { get; set; }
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
                StockLocationId = value.Id;
        }
    }

    public void SetFromDTO(StockFlowsDTO dto)
    {
        if (dto.StockLocation is not null)
            StockLocation = dto.StockLocation;
        if (dto.Product is not null)
            Product = dto.Product;

        FlowDate = dto.FlowDate;
        Quantity = dto.Quantity;
        FlowKind = dto.FlowKind;
        UserId = dto.UserId;
        Doc = dto.Doc ?? string.Empty;
    }
}