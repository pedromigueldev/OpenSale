using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Components.Pages.NCM.Data;
using OpenSale.Web.DTO;
using OpenSale.Web.Extensions;

namespace OpenSale.Web.Components.Pages.CEST.Data;
public class CestDto : BaseDTO
{
    [Required(ErrorMessage = "O campo 'Código CEST' é obrigatório.")]
    [Range(1, 9999999, ErrorMessage = "O campo 'Código CEST' deve ser um número positivo entre 1 e 9999999.")]
    public int CestId { get; set; }

    [Required(ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [StringLength(500, ErrorMessage = "A descrição pode ter no máximo 500 caracteres.")]
    public string Description { get; set; } = string.Empty;

    [NonEmptyArray(ErrorMessage = "Necessário ao menos 1 NCM.")]    
    public List<NcmDTO> NCMs { get; set; } = [];

    public string CestIdCode => CestId.ToString().PadLeft(7, '0');
}