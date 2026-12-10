using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;
public class StateDTO : BaseDTO
{
    [Required(ErrorMessage = "O código da unidade federativa é obrigatório.")]
    [Display(Name = "Código da UF")]
    [Range(1, 99, ErrorMessage = "O código da UF deve estar entre 1 e 99.")]
    public int FederalUnityCode { get; set; }

    [Required(ErrorMessage = "O nome completo do estado é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome completo não pode exceder 100 caracteres.")]
    [Display(Name = "Nome Completo do Estado")]
    public string UnityName { get; set; } = string.Empty;

    [Required(ErrorMessage = "A sigla do estado é obrigatória.")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "A sigla deve ter exatamente 2 caracteres.")]
    [Display(Name = "Sigla do Estado")]
    [RegularExpression(@"^[A-Z]{2}$", ErrorMessage = "A sigla deve conter apenas letras maiúsculas.")]
    public string UnityShortName { get; set; } = string.Empty;

    [Display(Name = "Estado")]
    public string FullDisplay => $"{UnityName} ({UnityShortName})";
}