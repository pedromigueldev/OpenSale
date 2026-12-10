using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;

public class CityDTO : BaseDTO
{
    [Required(ErrorMessage = "O código da unidade federativa é obrigatório.")]
    [Display(Name = "Código da UF")]
    [Range(1, 99, ErrorMessage = "O código da UF deve estar entre 1 e 99.")]
    public int FederalUnityCode { get; set; }

    [Required(ErrorMessage = "O nome da unidade federativa é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome da unidade federativa não pode exceder 100 caracteres.")]
    [Display(Name = "Nome da Unidade Federativa")]
    public string UnityName { get; set; } = string.Empty;

    [Required(ErrorMessage = "O código da cidade é obrigatório.")]
    [Display(Name = "Código da Cidade")]
    [Range(1, 9999999, ErrorMessage = "O código da cidade deve ser um número positivo.")]
    public int CityCode { get; set; }

    [Required(ErrorMessage = "O nome da cidade é obrigatório.")]
    [StringLength(200, ErrorMessage = "O nome da cidade não pode exceder 200 caracteres.")]
    [Display(Name = "Nome da Cidade")]
    public string CityName { get; set; } = string.Empty;

    [Required(ErrorMessage = "O estado é obrigatório.")]
    [Display(Name = "Estado")]
    public Guid StateId { get; set; }

    [Display(Name = "Estado")]
    public string? StateName { get; set; }
    public StateDTO? State { get; set; }

    [Display(Name = "Código Completo")]
    public string FullCode => $"{FederalUnityCode:D2}{CityCode:D7}";

    [Display(Name = "Cidade/UF")]
    public string CityStateDisplay => $"{CityName}/{UnityName}";
}