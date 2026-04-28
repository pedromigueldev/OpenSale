using System.ComponentModel.DataAnnotations;

namespace OpenSale.DTO;
public class StockLocationDTO : BaseDTO
{
    [StringLength(200, MinimumLength = 3, ErrorMessage = "O campo 'Descrição' deve ter entre 3 e 200 caracteres.")]
    [Required(ErrorMessage = "O campo 'Descrição' é obrigatório.", AllowEmptyStrings = false)]
    public string Description { get; set; } = string.Empty;
    [Required(ErrorMessage = "O campo 'Loja' é obrigatório.")]
    public ICollection<StockFlowsDTO> stockFlowsDTO = [];
    public Guid? StoreId { get; set; }
    public StoreDTO? Store
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                StoreId = value.Id;
            else
                StoreId = Guid.Empty;
        }
    }
    public DateTime? FlowDate { get; set; }
}
