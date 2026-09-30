

using System.ComponentModel.DataAnnotations;

namespace OpenSale.DTO;

public record BrandApiDto (
    Guid Id,
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O campo 'Descrição' deve ter no máximo 100 caracteres.")]
    [Required(ErrorMessage = "O campo 'Descrição' é obrigatório.", AllowEmptyStrings = false)]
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