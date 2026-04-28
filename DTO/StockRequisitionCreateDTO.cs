using System.ComponentModel.DataAnnotations;

namespace OpenSale.DTO;

public class StockRequisitionCreateDTO
{
    public StoreDTO? Store { get; set; }
    public Guid? StoreId { get; set; }

    [Required(ErrorMessage = "O campo 'Local de Origem' é obrigatório.")]
    public Guid? OriginStockLocationId { get; set; }
    public StockLocationDTO? OriginStockLocation { get; set; }

    [Required(ErrorMessage = "O campo 'Local de Destino' é obrigatório.")]
    public Guid? DestinationStockLocationId { get; set; }
    public StockLocationDTO? DestinationStockLocation { get; set; }

    public List<StockRequisitionItemDTO> Items { get; set; } = new();
}

public class StockRequisitionItemDTO
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProductId { get; set; }
    public ProductDTO? Product { get; set; }
    public decimal Quantity { get; set; }
}
