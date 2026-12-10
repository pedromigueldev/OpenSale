using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;

public class StockFlowsDTO : BaseDTO
{
    [Required(ErrorMessage = "O campo 'local de estoque' é obrigatório.")]
    public Guid? StockLocationId { get; set; }
    [Required(ErrorMessage = "O campo 'produto' é obrigatório.")]
    public Guid? StockProductId { get; set; }
    
    [Required(ErrorMessage = "O campo 'Stock' é obrigatório.")]
    public StockDTO? StockDTO { 
        get => field; 
        set
        {
            field = value;
            if (value is not null)
            {
                StockLocationId = value.StockLocationId;
                StockProductId = value.ProductId;
            }
        } 
    }

    [Required(ErrorMessage = "O campo 'Data do Movimento' é obrigatório.")]
    public DateTime? FlowDate { get; set; } = DateTime.UtcNow;

    [Required(ErrorMessage = "O campo 'Quantidade' é obrigatório.")]
    public decimal Quantity { get; set; }

    [Required(ErrorMessage = "O campo 'Tipo de Movimento' é obrigatório.")]
    public FlowKind FlowKind { get; set; } = FlowKind.Adjust;

    [Required(ErrorMessage = "O campo 'Usuário' é obrigatório.")]
    public string UserId { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "O campo 'Documento' deve ter no máximo 200 caracteres.")]
    public string? Doc { get; set; }
    public string? Observation { get; set; }
    public void SetFromDTO(StockFlowsDTO dto)
    {
        if (dto.StockDTO is not null)
            StockDTO = dto.StockDTO;

        if (dto.FlowDate.HasValue)
            FlowDate = dto.FlowDate;

        if (dto.Quantity != 0)
            Quantity = dto.Quantity;

        if (dto.FlowKind != default)
            FlowKind = dto.FlowKind;

        if (!string.IsNullOrWhiteSpace(dto.UserId))
            UserId = dto.UserId;

        if (!string.IsNullOrWhiteSpace(dto.Doc) && dto.Doc.Length <= 200)
            Doc = dto.Doc;
    }
}