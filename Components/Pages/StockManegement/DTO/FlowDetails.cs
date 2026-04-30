using System.ComponentModel.DataAnnotations;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Components.Pages.StockManegement.DTO;
public sealed record class FlowDetailsDTO : IValidatableObject {
    public int Id { get; set; }
    [Required(ErrorMessage = "Loja é obrigatória para continuar")]
    public StoreDTO? Store { get; set; }
    [Required(ErrorMessage = "Local de estoque é obrigatório para continuar")]
    public StockLocationDTO? StockLocation { get; set; }
    [Required(ErrorMessage = "Produto é obrigatório para continuar")]
    public ProductDTO? ProductDTO { get; set; }
    public FlowDirection Direction { get; set; }
    public DateTime? FlowDate { get; set; } = DateTime.UtcNow;
    public string Obs { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public StockFlowsDTO ToStockFlowsDTOAndClearObsQuantityProduct(string userId, FlowKind flowKind = FlowKind.Adjust)
    {
        if (StockLocation?.Id == null)
            throw new ArgumentException("StockLocation.Id is required");
        if (ProductDTO?.Id == null)
            throw new ArgumentException("ProductDTO.Id is required");

        var signedQuantity = Direction == FlowDirection.Outflow ? -Math.Abs(Quantity) : Math.Abs(Quantity);
        var res = new StockFlowsDTO
        {
            StockLocationId = StockLocation.Id,
            StockProductId = ProductDTO.Id,
            FlowDate = FlowDate ?? DateTime.UtcNow,
            Quantity = signedQuantity,
            FlowKind = flowKind,
            UserId = userId,
            Doc = null,
            Observation = Obs
        };

        Quantity = 0;
        ProductDTO = null;
        Obs = string.Empty;
        
        return res;
    }

    public FlowDetailsDTO CopyAndClearObsQuantityProductWithID(int Id) {

        var res = this with
        {
            Id = Id
        };

        Quantity = 0;
        ProductDTO = null;
        Obs = string.Empty;
        return res;
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Quantity <= 0.01m || Quantity >= decimal.MaxValue)
        {
            yield return new ValidationResult(
                "A quantidade não pode ser igual a ou menor que 0.",
                [nameof(Quantity)]
            );
        }
    }
};