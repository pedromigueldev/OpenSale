using System.ComponentModel.DataAnnotations;

namespace OpenSale.DTO;

public record SubgrouopApiDTO (
    [Required]
    Guid Id,
    [Required]
    Guid GroupId,
    [Required]
    [MinLength(3)]
    string Description
) : IBaseAPIDTO;
public static partial class MaketingMapper
{
    extension (SubgrouopApiDTO section)
    {
        public SubgroupDTO ToDomainDTO()
        {
            return new ()
            {
                Id = section.Id,
                Description = section.Description,
                Group = new GroupDTO() { Id = section.GroupId }
            };
        }
    }

    extension (SubgroupDTO dto)
    {
        public SubgrouopApiDTO ToApiDTO() => new (
            Id: dto.Id,
            Description: dto.Description,
            GroupId: dto.GroupId
        );
    }
}