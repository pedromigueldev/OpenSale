using System.ComponentModel.DataAnnotations;
using OpenSale.Model;

namespace OpenSale.DTO;

public class CSTDTO : BaseDTO, IValidatableObject
{
    [Required(ErrorMessage = "O campo 'Código CST' é obrigatório.")]
    [StringLength(4, MinimumLength = 2, ErrorMessage = "O campo 'Código CST' deve ter entre 2 e 4 caracteres.")]
    [RegularExpression(@"^\d+$", ErrorMessage = "O código CST deve conter apenas números.")]
    public string CSTCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [StringLength(200, ErrorMessage = "A descrição pode ter no máximo 200 caracteres.")]
    public string Description { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrEmpty(Description) && Description.Length < 5)
        {
            yield return new ValidationResult(
                "A descrição deve ter pelo menos 5 caracteres para ser significativa.",
                [nameof(Description)]
            );
        }
    }
}