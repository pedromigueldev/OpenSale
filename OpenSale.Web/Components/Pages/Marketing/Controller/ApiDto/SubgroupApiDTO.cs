using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Extensions;

namespace OpenSale.Web.DTO;

public record SubgroupApiDTO (
    [NotEmptyGuid]
    Guid Id,
    [Required]
    Guid GroupId,
    [Required]
    [MinLength(3)]
    string Description
);
public static partial class MaketingMapper
{
    extension (SubgroupApiDTO section)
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
        public SubgroupApiDTO ToApiDTO() => new (
            Id: dto.Id,
            Description: dto.Description,
            GroupId: dto.GroupId
        );
    }
}