using System.ComponentModel.DataAnnotations;

namespace OpenSale.Web.DTO;

public class EncarteItemDTO : BaseDTO, IValidatableObject
{
    [Required(ErrorMessage = "O campo 'Produto' é obrigatório.")]
    public Guid ProductId { get; set; }

    [Required(ErrorMessage = "O campo 'Preço' é obrigatório.")]
    [Range(0, double.MaxValue, ErrorMessage = "O preço deve ser maior ou igual a 0.")]
    public decimal Price { get; set; }

    public ProductDTO? Product
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                ProductId = value.Id;
            else ProductId = Guid.Empty;
        }
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Price < 0)
        {
            yield return new ValidationResult(
                "O preço não pode ser negativo.",
                [nameof(Price)]
            );
        }
    }

    public void SetFromDTO(EncarteItemDTO dto)
    {
        Id = dto.Id;
        ShortId = dto.ShortId;
        ProductId = dto.ProductId;
        Price = dto.Price;
        Product = dto.Product;
        CreatedAt = dto.CreatedAt;
        UpdatedAt = dto.UpdatedAt;
    }

    public override bool Equals(object? obj)
    {
        return obj is EncarteItemDTO other && Id == other.Id;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
