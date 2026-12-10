
using System.Collections.Immutable;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using OpenSale.Web.Components.Pages.Store.Data;
using OpenSale.Web.DTO;

namespace OpenSale.Web.Components.Pages.StockRequisition.DTO;
public record class StockReqDTO(string UserId) : IValidatableObject
{
    public StoreDTO? Store
    {
        get => field;
        set
        {
            field = value;
            StoreId = value switch
            {
                var a when a is not null => a.Id,
                _ => Guid.Empty
            };
        }
    }
    public Guid StoreId { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "O campo 'Local de Origem' é obrigatório.")]
    public Guid OriginStockLocationId { get; set; }

    public StockLocationDTO? OriginStockLocation
    {
        get => field;
        set
        {
            field = value;
            OriginStockLocationId = value switch
            {
                var a when a is not null => a.Id,
                _ => Guid.Empty
            };
        }
    }

    [Required(ErrorMessage = "O campo 'Local de Destino' é obrigatório.")]
    public Guid DestinationStockLocationId { get; set; }
    public StockLocationDTO? DestinationStockLocation
    {
        get => field;
        set
        {
            field = value;
            DestinationStockLocationId = value switch
            {
                var a when a is not null => a.Id,
                _ => Guid.Empty
            };
        }
    }
    public ImmutableList<StockRequisitionItemDTO> Items { get; set; } = [];
    public StockRequestDTO ToStockRequestDTO()
    {
        return new StockRequestDTO
        {
            UserId = UserId,
            OriginStockLocationId = OriginStockLocationId,
            DestinationStockLocationId = DestinationStockLocationId,
            Items = [.. Items.Select(item => new StockRequestItemDTO
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity
            })]
        };
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (OriginStockLocationId == DestinationStockLocationId)
            yield return new ValidationResult("Origem e destino não podem ser os mesmos", [nameof(OriginStockLocation), nameof(DestinationStockLocation)]);

        if (Items.Count < 1)
            yield return new ValidationResult("Adicione pelo menos um item à requisição.", [nameof(Items)]);
    }
}

public record StockRequisitionItemDTO
{
    public Guid ProductId { get; set; }
    public ProductDTO? Product
    {
        get => field;
        set
        {
            field = value;
            ProductId = value?.Id  switch
            {
                null => Guid.Empty,
                Guid Id => Id
            };
        }
    }
    
    [Required(ErrorMessage = "O campo 'Quantidade' é obrigatório.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "A quantidade deve ser maior que zero.")]
    public decimal Quantity { get; set; } = 0;
}
