using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Components.Pages.Store.Data;

namespace OpenSale.Web.DTO;

public class StockRequisitionDTO : BaseDTO, IValidatableObject
{
    [Required(ErrorMessage = "O campo 'Produto' é obrigatório.")]
    public Guid ProductId { get; set; }

    [Required(ErrorMessage = "O campo 'Local de Origem' é obrigatório.")]
    public Guid OriginStockLocationId { get; set; }

    [Required(ErrorMessage = "O campo 'Local de Destino' é obrigatório.")]
    public Guid DestinationStockLocationId { get; set; }

    [Required(ErrorMessage = "O campo 'Data da Requisição' é obrigatório.")]
    public DateTime? RequisitionDate { get; set; } = DateTime.UtcNow;

    [Required(ErrorMessage = "O campo 'Quantidade' é obrigatório.")]
    [Range(0.0001, double.MaxValue, ErrorMessage = "A quantidade deve ser maior que zero.")]
    public decimal Quantity { get; set; }

    [Required(ErrorMessage = "O campo 'Usuário' é obrigatório.")]
    public string UserId { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "O campo 'Observação' deve ter no máximo 1000 caracteres.")]
    public string? Observation { get; set; }
    public StoreDTO? GetStoreDTO => OriginStockLocation?.Store ?? DestinationStockLocation?.Store;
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

    public virtual StockLocationDTO? OriginStockLocation
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                OriginStockLocationId = value.Id;
        }
    }

    public virtual StockLocationDTO? DestinationStockLocation
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                DestinationStockLocationId = value.Id;
        }
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        IEnumerable<ValidationResult> errors = [];

        // Validate that origin and destination are different
        if (OriginStockLocationId == DestinationStockLocationId)
        {
            errors = errors.Append(new ValidationResult(
                "O local de origem deve ser diferente do local de destino.",
                [nameof(OriginStockLocationId), nameof(DestinationStockLocationId)]
            ));
        }

        // Validate that both locations belong to the same store
        if (OriginStockLocation is not null && DestinationStockLocation is not null)
        {
            if (OriginStockLocation.StoreId != DestinationStockLocation.StoreId)
            {
                errors = errors.Append(new ValidationResult(
                    "Os locais de origem e destino devem pertencer à mesma loja.",
                    [nameof(OriginStockLocationId), nameof(DestinationStockLocationId)]
                ));
            }
        }

        return errors;
    }
}
