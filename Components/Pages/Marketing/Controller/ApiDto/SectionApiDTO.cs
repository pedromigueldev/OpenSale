using System.ComponentModel.DataAnnotations;

namespace OpenSale.DTO;

public record SectionApiDTO (
    [Required]
    Guid Id,
    [Required][MinLength(3)]
    string Description,
    List<GroupApiDTO> Groups
) : IBaseAPIDTO;

public static partial class MaketingMapper
{
    extension (SectionApiDTO section)
    {
        public SectionDTO ToDomainDTO()
        {
            return new ()
            {
              Description = section.Description,
              Groups = [.. section.Groups.Select(e => e.ToDomainDTO())],
              Id = section.Id
            };
        }
    }

    extension (SectionDTO dto)
    {
        public SectionApiDTO ToApiDTO() => new (
            Id: dto.Id,
            Description: dto.Description,
            Groups: [.. dto.Groups.Select(e => e.ToApiDTO())]
        );
    }
}