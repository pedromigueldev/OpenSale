

using System.ComponentModel.DataAnnotations;

namespace OpenSale.Web.DTO;

public class BrandDTO : BaseDTO
{
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O campo 'Descrição' deve ter no máximo 100 caracteres.")]
    [Required(ErrorMessage = "O campo 'Descrição' é obrigatório.", AllowEmptyStrings = false)]
    public string Description { get; set; } = string.Empty;
}