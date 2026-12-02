using System.ComponentModel.DataAnnotations;
using Humanizer;
using Microsoft.EntityFrameworkCore;
using OpenSale.Components.Pages.Store.Data;
using OpenSale.Context;
using OpenSale.Model;

namespace OpenSale.DTO;

public record EncarteStoreApiDTO(
    [Required]
    Guid Id,
    [Required]
    Guid StoreId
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

        if (dbContext.Store.Any(e => e.Id == StoreId))
        {
            yield return new ("Store {} does not exists.".FormatWith(StoreId), [nameof(StoreId)]); 
        }
    }
}

public static partial class ApiMapper
{
    extension (EncarteStoreApiDTO section)
    {
        public EncarteStoreDTO ToDomainDTO()
        {
            return new ()
            {
              Id = section.Id,
              Store = new StoreDTO() { Id = section.StoreId }
            };
        }
    }

    extension (EncarteStoreDTO dto)
    {
        public EncarteStoreApiDTO ToApiDTO() => new (
            Id: dto.Id,
            StoreId: dto.StoreId
        );
    }
}