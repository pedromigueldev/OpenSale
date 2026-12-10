using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;

public class StockRequestDTO : BaseDTO
{
    public Status RequestStatus { get; set; } = Status.ACTIVE;
    public string UserId { get; set; } = string.Empty;
    [Required(ErrorMessage = "O campo 'Local de Origem' é obrigatório.")]
    public Guid? OriginStockLocationId { get; set; }
    public StockLocationDTO? OriginStockLocation
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                OriginStockLocationId = value.Id;
        }
    }

    [Required(ErrorMessage = "O campo 'Local de Destino' é obrigatório.")]
    public Guid? DestinationStockLocationId { get; set; }
    public StockLocationDTO? DestinationStockLocation
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                DestinationStockLocationId = value.Id;
        }
    }

    public List<StockRequestItemDTO> Items { get; set; } = [];

    public override bool Equals(object? obj) =>
        obj is StockRequestDTO other && Id == other.Id;

    public override int GetHashCode() =>
        Id.GetHashCode();
}
