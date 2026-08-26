using System.ComponentModel.DataAnnotations;
using Microsoft.FluentUI.AspNetCore.Components.Extensions;
using OpenSale.Model;

namespace OpenSale.DTO;

public class CfopDTO : BaseDTO, IValidatableObject
{
    [Required(ErrorMessage = "Código CFOP é obrigatório.")]
    [StringLength(4, MinimumLength = 4, ErrorMessage = "Código deve ter exatamente 4 dígitos.")]
    [RegularExpression(@"^\d{4}$", ErrorMessage = "Código deve conter apenas 4 dígitos numéricos.")]
    public string Codigo { get; set; } = "";

    [Required(ErrorMessage = "Descrição é obrigatória.")]
    [StringLength(300, ErrorMessage = "Descrição deve ter no máximo 300 caracteres.")]
    public string Descricao { get; set; } = "";

    public string TipoDescricao => ((string.IsNullOrEmpty(Codigo) || Codigo.Length < 1) switch
    {
        true => CfopType.Desconhecido,
        _ => Codigo[0].ToString() switch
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
        if (string.IsNullOrWhiteSpace(Codigo))
        {
            yield return new ValidationResult("Código CFOP é obrigatório.", [nameof(Codigo)]);
            yield break;
        }

        if (Codigo.Length >= 1)
        {
            var firstDigit = Codigo[0];
            if (!char.IsDigit(firstDigit))
            {
                yield return new ValidationResult(
                    "Primeiro dígito deve ser numérico.", 
                    [nameof(Codigo)]);
            }
            else
            {
                var digit = int.Parse(firstDigit.ToString());
                if (digit < 1 || digit > 7 || digit == 4)
                {
                    yield return new ValidationResult(
                        "Primeiro dígito deve ser 1, 2, 3 (entrada) ou 5, 6, 7 (saída).", 
                        [nameof(Codigo)]);
                }
            }
        }

        if (Codigo.Length >= 2)
        {
            var secondDigit = Codigo[1];
            if (!char.IsDigit(secondDigit))
            {
                yield return new ValidationResult(
                    "Segundo dígito deve ser numérico.",
                    [nameof(Codigo)]);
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
                Codigo = model.Codigo,
                Descricao = model.Descricao,
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt,
                Status = model.Status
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
            return new Cfop
            {
                Codigo = dto.Codigo,
                Descricao = dto.Descricao,
                CreatedAt = dto.CreatedAt,
                UpdatedAt = dto.UpdatedAt,
                Status = dto.Status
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
            Codigo = codigo,
            Descricao = descricao
        };
    }

    public static CfopDTO CreateSaida(string codigo = "", string descricao = "")
    {
        return new CfopDTO
        {
            Codigo = codigo,
            Descricao = descricao
        };
    }
}
