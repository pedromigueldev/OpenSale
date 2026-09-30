using System.ComponentModel.DataAnnotations;

namespace OpenSale.DTO;

public record GroupApiDTO (
    [Required]
    Guid Id,
    [Required]
    Guid SectionId,
    [Required]
    [MinLength(3)]
    string Description,
    List<SubgrouopApiDTO> Items
) : IBaseAPIDTO;

public static partial class MaketingMapper
{
    extension (GroupApiDTO section)
    {
        public GroupDTO ToDomainDTO()
        {
            return new ()
            {
              Id = section.Id,
              Description = section.Description,
              Items = [.. section.Items.Select(e => e.ToDomainDTO())],
              Section = new () { Id = section.Id }
            };
        }
    }

    extension (GroupDTO dto)
    {
        public GroupApiDTO ToApiDTO() => new (
            Id: dto.Id,
            Description: dto.Description,
            Items: [.. dto.Items.Select(e => e.ToApiDTO())],
            SectionId: dto.SectionId
        );
    }
}