using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;

public class CSTDTO : BaseDTO, IValidatableObject
{
    [Required(ErrorMessage = "O campo 'Código CST' é obrigatório.")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "O campo 'Código CST' deve ter 2 caracteres.")]
    [RegularExpression(@"^\d+$", ErrorMessage = "O código CST deve conter apenas números.")]
    public string CSTCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [StringLength(200, ErrorMessage = "A descrição pode ter no máximo 200 caracteres.")]
    public string Description { get; set; } = string.Empty;
    public TableADTO? TableA { get; set; }
    public TableBDTO? TableB { get; set; }
    public string CodeA => $"{TableA?.Code}";
    public string CodeB => $"{TableB?.Code}";
    public string Code => $"{TableA?.Code}{TableB?.Code}";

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

    public void SetFromDTO(CSTDTO dto)
    {
        Id = dto.Id;
        CreatedAt = dto.CreatedAt;
        UpdatedAt = dto.UpdatedAt;
        CSTCode = dto.CSTCode;
        Description = dto.Description;
        TableA = dto.TableA;
        TableB = dto.TableB;
    }
}