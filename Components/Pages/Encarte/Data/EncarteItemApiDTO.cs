using System.ComponentModel.DataAnnotations;
using Humanizer;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.Model;

namespace OpenSale.DTO;

public record EncarteItemApiDTO(
    [Required]
    Guid Id,
    [Required]
    Guid ProductId,
    [Required]
    [Range(0, double.MaxValue)]
    decimal Price
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var dbContext = validationContext.GetRequiredService<ApiContext>();

        if (dbContext is null)
        {
            yield return new ValidationResult("Validation failed due to internal error.", []);
            yield break;
        }

        if (dbContext.Product.Any(e => e.Id == ProductId))
        {
            yield return new ("Product id {} does not exists.".FormatWith(ProductId), [nameof(ProductId)]); 
        }
    }
}

public static partial class ApiMapper
{
    extension (EncarteItemApiDTO section)
    {
        public EncarteItemDTO ToDomainDTO()
        {
            return new ()
            {
              Id = section.Id,
              Product = new ProductDTO() { Id = section.Id },
              Price = section.Price,
            };
        }
    }

    extension (EncarteItemDTO dto)
    {
        public EncarteItemApiDTO ToApiDTO() => new (
            Id: dto.Id,
            Price: dto.Price,
            ProductId: dto.ProductId
        );
    }
}