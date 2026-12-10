using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Components.Pages.CEST.Data;
using OpenSale.Web.DTO;

namespace OpenSale.Web.Components.Pages.NCM.Data;

public class NcmDTO : BaseDTO, IValidatableObject
{
    [Required(ErrorMessage = "O campo 'Código NCM' é obrigatório.")]
    [StringLength(8, MinimumLength = 8, ErrorMessage = "O campo 'Código NCM' deve conter exatamente 8 caracters.")]
    public string NCMId { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "O campo 'Exceção' deve ser um número positivo.")]
    public int? Exeption { get; set; }

    [Required(ErrorMessage = "O campo 'Tipo' é obrigatório.")]
    [Range(0, int.MaxValue, ErrorMessage = "O campo 'Tipo' deve ser um número positivo.")]
    public int Type { get; set; }

    [Required(ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [StringLength(500, ErrorMessage = "A descrição pode ter no máximo 500 caracteres.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo 'Aliquota Federal' é obrigatório.")]
    [Range(0, 100, ErrorMessage = "A 'Aliquota Federal' deve estar entre 0 e 100.")]
    public decimal FederalTaxRate { get; set; }

    [Required(ErrorMessage = "O campo 'Aliquota Estadual' é obrigatório.")]
    [Range(0, 100, ErrorMessage = "A 'Aliquota Estadual' deve estar entre 0 e 100.")]
    public decimal StateTaxRate { get; set; }

    [Required(ErrorMessage = "O campo 'Aliquota Municipal' é obrigatório.")]
    [Range(0, 100, ErrorMessage = "A 'Aliquota Municipal' deve estar entre 0 e 100.")]
    public decimal CityTaxRate { get; set; }

    [Required(ErrorMessage = "O campo 'Vigência - Início' é obrigatório.")]
    public DateTime? InitialTerm { get; set; }

    [Required(ErrorMessage = "O campo 'Vigência - Fim' é obrigatório.")]
    public DateTime? EndTerm { get; set; }

    [StringLength(200, ErrorMessage = "O campo 'Serial' pode ter no máximo 200 caracteres.")]
    public string Serial { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo 'Versão' é obrigatório.")]
    [StringLength(100, ErrorMessage = "O campo 'Versão' pode ter no máximo 100 caracteres.")]
    public string Version { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "O campo 'Origem' pode ter no máximo 200 caracteres.")]
    public string Origin { get; set; } = string.Empty;
    public List<CestDto> Cests { get; set; } = [];
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndTerm < InitialTerm)
        {
            yield return new ValidationResult(
                "A data final da vigência não pode ser menor que a data inicial.",
                [nameof(EndTerm), nameof(InitialTerm)]
            );
        }
    }
}
