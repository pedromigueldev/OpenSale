

using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Extensions;

namespace OpenSale.Web.DTO;

public record BrandApiDto (
    [NotEmptyGuid]
    Guid Id,
    [StringLength(100, MinimumLength = 3)]
    [Required]
    string Description
);

public static class BrandApiMapper {
    extension (BrandApiDto brandApiDto)
    {
        public BrandDTO ToDomainDTO ()
        {
            return new ()
            {
                Id = brandApiDto.Id,
                Description = brandApiDto.Description
            };
        }
    }

    extension (BrandDTO brandDTO)
    {
        public BrandApiDto ToApiDTO () => new (Id: brandDTO.Id, Description: brandDTO.Description);
    }
}