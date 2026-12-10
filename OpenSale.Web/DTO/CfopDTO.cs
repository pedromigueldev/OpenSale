using System.ComponentModel.DataAnnotations;
using Microsoft.FluentUI.AspNetCore.Components.Extensions;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;

public class CfopDTO : BaseDTO, IValidatableObject
{

    [Required(ErrorMessage = "Código CFOP é obrigatório.")]
    [StringLength(4, MinimumLength = 4, ErrorMessage = "Código deve ter exatamente 4 dígitos.")]
    [RegularExpression(@"^\d{4}$", ErrorMessage = "Código deve conter apenas 4 dígitos numéricos.")]
    public new string? Id { get; set; } = "";

    [Required(ErrorMessage = "Descrição é obrigatória.")]
    [StringLength(300, ErrorMessage = "Descrição deve ter no máximo 300 caracteres.")]
    public string Descricao { get; set; } = "";

    public string TipoDescricao => ((string.IsNullOrEmpty(Id) || Id.Length < 1) switch
    {
        true => CfopType.Desconhecido,
        _ => Id[0].ToString() switch
        {
            "1" => CfopType.Entrada,
            "2" => CfopType.Entrada,
            "3" => CfopType.Entrada,
            "5" => CfopType.Saida,
            "6" => CfopType.Saida,
            "7" => CfopType.Saida,
            _ => CfopType.Desconhecido
        }
    }).GetDescription()!;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Id))
        {
            yield return new ValidationResult("Código CFOP é obrigatório.", [nameof(Id)]);
            yield break;
        }

        if (Id.Length >= 1)
        {
            var firstDigit = Id[0];
            if (!char.IsDigit(firstDigit))
            {
                yield return new ValidationResult(
                    "Primeiro dígito deve ser numérico.", 
                    [nameof(Id)]);
            }
            else
            {
                var digit = int.Parse(firstDigit.ToString());
                if (digit < 1 || digit > 7 || digit == 4)
                {
                    yield return new ValidationResult(
                        "Primeiro dígito deve ser 1, 2, 3 (entrada) ou 5, 6, 7 (saída).", 
                        [nameof(Id)]);
                }
            }
        }

        if (Id.Length >= 2)
        {
            var secondDigit = Id[1];
            if (!char.IsDigit(secondDigit))
            {
                yield return new ValidationResult(
                    "Segundo dígito deve ser numérico.",
                    [nameof(Id)]);
            }
        }
    }
}


public static class CfopMapper
{
    extension(Cfop model)
    {
        public CfopDTO ShallowModelToDTO()
        {
            if (model is null)
                return new CfopDTO();

            return new CfopDTO
            {
                Id = model.Id,
                Descricao = model.Descricao,
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt,
            };
        }

        public CfopDTO ModelToDTO()
        {
            return model.ShallowModelToDTO();
        }
    }

    extension(CfopDTO dto)
    {
        public Cfop DTOToModel()
        {
            if (dto.Id is null) throw new InvalidCastException("Id of Cfop cannot be null");
            return new Cfop
            {
                Id = dto.Id,
                Descricao = dto.Descricao,
                CreatedAt = dto.CreatedAt,
                UpdatedAt = dto.UpdatedAt,
            };
        }

        public Either<ValidationResult, Cfop> ToDomain()
        {
            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(dto);

            if (!Validator.TryValidateObject(
                    dto,
                    context,
                    validationResults,
                    validateAllProperties: true))
            {
                var firstError = validationResults.First();

                return new ValidationResult(
                    firstError.MemberNames.FirstOrDefault() ?? "",
                    new[] { firstError.ErrorMessage ?? "" }
                );
            }

            return dto.DTOToModel();
        }
    }

    public static CfopDTO CreateEntrada(string codigo = "", string descricao = "")
    {
        return new CfopDTO
        {
            Id = codigo,
            Descricao = descricao
        };
    }

    public static CfopDTO CreateSaida(string codigo = "", string descricao = "")
    {
        return new CfopDTO
        {
            Id = codigo,
            Descricao = descricao
        };
    }
}
