using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Extensions;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;

public record EncarteApiDTO(
    [NotEmptyGuid]
    Guid Id,
    [Required]
    DateTime StartDate,
    [Required]
    DateTime EndDate,
    [StringLength(40, MinimumLength = 3)]
    string Description,
    List<EncarteStoreApiDTO> EncarteStores,
    List<EncarteItemApiDTO> Items,
    Status EncarteStatus = Status.PENDING
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        return EncarteDTO.IsValid(this.ToDomainDTO());
    }
}

public static partial class ApiMapper
{
    extension (EncarteApiDTO section)
    {
        public EncarteDTO ToDomainDTO()
        {
            return new ()
            {
              Id = section.Id,
              Description = section.Description,
              Items = [.. section.Items.Select(e => e.ToDomainDTO())],
              EncarteStores = [.. section.EncarteStores.Select(e => e.ToDomainDTO())],
              EncarteStatus = section.EncarteStatus,
              StartDate = section.StartDate,
              EndDate = section.EndDate
            };
        }
    }

    extension (EncarteDTO dto)
    {
        public EncarteApiDTO ToApiDTO() => new (
            Id: dto.Id,
            Description: dto.Description,
            Items: [.. dto.Items.Select(e => e.ToApiDTO())],
            EncarteStores: [.. dto.EncarteStores.Select(e => e.ToApiDTO())],
            EndDate: dto.EndDate,
            StartDate: dto.StartDate,
            EncarteStatus: dto.EncarteStatus
        );
    }
}