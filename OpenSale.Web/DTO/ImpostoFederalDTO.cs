using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;

/// <summary>
/// DTO for ImpostoFederal entity
/// </summary>
public class ImpostoFederalDTO : BaseDTO, IValidatableObject
{
    [Required(ErrorMessage = "Descrição é obrigatória")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Descrição deve ter entre 3 e 200 caracteres")]
    public string Descricao { get; set; } = "";

    [Required(ErrorMessage = "CST PIS Saída é obrigatório")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "CST PIS Saída deve ter exatamente 2 caracteres")]
    [RegularExpression(@"^[0-9]{2}$", ErrorMessage = "CST PIS Saída deve conter apenas números")]
    public string? CstPisSaidaId { get; set; }

    [Required(ErrorMessage = "CST PIS Entrada é obrigatório")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "CST PIS Entrada deve ter exatamente 2 caracteres")]
    [RegularExpression(@"^[0-9]{2}$", ErrorMessage = "CST PIS Entrada deve conter apenas números")]
    public string? CstPisEntradaId { get; set; }

    [Required(ErrorMessage = "Alíquota PIS Saída é obrigatória")]
    [Range(0, 99.9999, ErrorMessage = "Alíquota PIS Saída deve estar entre 0% e 99,9999%")]
    public decimal AliqPisSaida { get; set; } = 0;

    [Required(ErrorMessage = "Alíquota PIS Entrada é obrigatória")]
    [Range(0, 99.9999, ErrorMessage = "Alíquota PIS Entrada deve estar entre 0% e 99,9999%")]
    public decimal AliqPisEntrada { get; set; } = 0;

    [Required(ErrorMessage = "CST COFINS Saída é obrigatório")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "CST COFINS Saída deve ter exatamente 2 caracteres")]
    [RegularExpression(@"^[0-9]{2}$", ErrorMessage = "CST COFINS Saída deve conter apenas números")]
    public string? CstCofinsSaidaId { get; set; }

    [Required(ErrorMessage = "CST COFINS Entrada é obrigatório")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "CST COFINS Entrada deve ter exatamente 2 caracteres")]
    [RegularExpression(@"^[0-9]{2}$", ErrorMessage = "CST COFINS Entrada deve conter apenas números")]
    public string? CstCofinsEntradaId { get; set; }

    [Required(ErrorMessage = "Alíquota COFINS Saída é obrigatória")]
    [Range(0, 99.9999, ErrorMessage = "Alíquota COFINS Saída deve estar entre 0% e 99,9999%")]
    public decimal AliqCofinsSaida { get; set; } = 0;

    [Required(ErrorMessage = "Alíquota COFINS Entrada é obrigatória")]
    [Range(0, 99.9999, ErrorMessage = "Alíquota COFINS Entrada deve estar entre 0% e 99,9999%")]
    public decimal AliqCofinsEntrada { get; set; } = 0;

    // Navigation properties
    public List<ProductDTO>? Products { get; set; }

    public TabelaBPisCofinsDTO? CstPisSaida { get; 
    set {
        field = value;
        CstPisSaidaId = value?.Codigo;
    } }
    public TabelaBPisCofinsDTO? CstPisEntrada { get; 
    set {
        field = value;
        CstPisEntradaId = value?.Codigo;
    } }
    public TabelaBPisCofinsDTO? CstCofinsSaida { get; 
    set {
        field = value;
        CstCofinsSaidaId = value?.Codigo;
    } }
    public TabelaBPisCofinsDTO? CstCofinsEntrada { get; 
    set {
        field = value;
        CstCofinsEntradaId = value?.Codigo;
    } }

    /// <summary>
    /// Custom validation for business rules
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Validate PIS/COFINS consistency
        if (AliqPisSaida > 0 && string.IsNullOrEmpty(CstPisSaidaId))
        {
            yield return new ValidationResult(
                "CST PIS Saída é obrigatório quando alíquota é maior que zero",
                [nameof(CstPisSaidaId)]
            );
        }

        if (AliqPisEntrada > 0 && string.IsNullOrEmpty(CstPisEntradaId))
        {
            yield return new ValidationResult(
                "CST PIS Entrada é obrigatório quando alíquota é maior que zero",
                [nameof(CstPisEntradaId)]
            );
        }

        if (AliqCofinsSaida > 0 && string.IsNullOrEmpty(CstCofinsSaidaId))
        {
            yield return new ValidationResult(
                "CST COFINS Saída é obrigatório quando alíquota é maior que zero",
                [nameof(CstCofinsSaidaId)]
            );
        }

        if (AliqCofinsEntrada > 0 && string.IsNullOrEmpty(CstCofinsEntradaId))
        {
            yield return new ValidationResult(
                "CST COFINS Entrada é obrigatório quando alíquota é maior que zero",
                [nameof(CstCofinsEntradaId)]
            );
        }

        // Validate CST codes format
        if (!string.IsNullOrEmpty(CstPisSaidaId) && !IsValidCstCode(CstPisSaidaId))
        {
            yield return new ValidationResult(
                "CST PIS Saída deve ser um código válido (01-09, 49-99)",
                [nameof(CstPisSaidaId)]
            );
        }

        if (!string.IsNullOrEmpty(CstPisEntradaId) && !IsValidCstCode(CstPisEntradaId))
        {
            yield return new ValidationResult(
                "CST PIS Entrada deve ser um código válido (01-09, 49-99)",
                [nameof(CstPisEntradaId)]
            );
        }

        if (!string.IsNullOrEmpty(CstCofinsSaidaId) && !IsValidCstCode(CstCofinsSaidaId))
        {
            yield return new ValidationResult(
                "CST COFINS Saída deve ser um código válido (01-09, 49-99)",
                [nameof(CstCofinsSaidaId)]
            );
        }

        if (!string.IsNullOrEmpty(CstCofinsEntradaId) && !IsValidCstCode(CstCofinsEntradaId))
        {
            yield return new ValidationResult(
                "CST COFINS Entrada deve ser um código válido (01-09, 49-99)",
                [nameof(CstCofinsEntradaId)]
            );
        }
    }

    /// <summary>
    /// Validates CST code format (01-09, 49-99)
    /// </summary>
    private static bool IsValidCstCode(string code)
    {
        if (string.IsNullOrEmpty(code) || code.Length != 2)
            return false;

        if (!int.TryParse(code, out int numericCode))
            return false;

        return (numericCode >= 1 && numericCode <= 9) || 
               (numericCode >= 49 && numericCode <= 99);
    }
}

public static class ImpostoFederalMapper
{
    // Model to DTO extensions
    extension(ImpostoFederal model)
    {
        public ImpostoFederalDTO ShallowModelToDTO()
        {
            if (model is null)
                return new ImpostoFederalDTO();

            return new ImpostoFederalDTO
            {
                Id = model.Id,
                Descricao = model.Descricao,
                AliqPisSaida = model.AliqPisSaida,
                AliqPisEntrada = model.AliqPisEntrada,
                CstPisSaida = model.CstPisSaida?.ModelToDTO() ?? new () { Codigo = model.CstPisSaidaId },
                CstPisEntrada = model.CstPisEntrada?.ModelToDTO() ?? new () { Codigo = model.CstPisEntradaId },
                CstCofinsSaida = model.CstCofinsSaida?.ModelToDTO() ?? new () { Codigo = model.CstCofinsSaidaId },
                CstCofinsEntrada = model.CstCofinsEntrada?.ModelToDTO() ?? new () { Codigo = model.CstCofinsEntradaId },
                AliqCofinsSaida = model.AliqCofinsSaida,
                AliqCofinsEntrada = model.AliqCofinsEntrada,
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt
            };
        }

        public ImpostoFederalDTO ModelToDTO()
        {
            var dto = model.ShallowModelToDTO();
            
            if (model.Products != null && model.Products.Count != 0)
                dto.Products = [.. model.Products.Select(p => Product.ShallowModelToDTO(p))];
            
            return dto;
        }
    }

    // DTO to Model extensions
    extension(ImpostoFederalDTO dto)
    {
        public ImpostoFederal DTOToModel()
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(dto.CstPisSaidaId, $"dto.CstPisSaidaId cannot be empty");
            ArgumentException.ThrowIfNullOrWhiteSpace(dto.CstPisEntradaId, $"dto.CstPisEntradaId cannot be empty");
            ArgumentException.ThrowIfNullOrWhiteSpace(dto.CstCofinsSaidaId, $"dto.CstCofinsSaidaId cannot be empty");
            ArgumentException.ThrowIfNullOrWhiteSpace(dto.CstCofinsEntradaId, $"dto.CstCofinsEntradaId cannot be empty");

            return new ImpostoFederal
            {
                Descricao = dto.Descricao,
                CstPisSaidaId = dto.CstPisSaidaId,
                CstPisEntradaId = dto.CstPisEntradaId,
                AliqPisSaida = dto.AliqPisSaida,
                AliqPisEntrada = dto.AliqPisEntrada,
                CstCofinsSaidaId = dto.CstCofinsSaidaId,
                CstCofinsEntradaId = dto.CstCofinsEntradaId,
                AliqCofinsSaida = dto.AliqCofinsSaida,
                AliqCofinsEntrada = dto.AliqCofinsEntrada,
            };
        }

        public Either<ValidationResult, ImpostoFederal> ToDomain()
        {
            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(dto);
            
            if (!Validator.TryValidateObject(dto, context, validationResults, true))
            {
                var firstError = validationResults.First();
                return new ValidationResult(
                    firstError.MemberNames.FirstOrDefault() ?? "", 
                    [firstError.ErrorMessage ?? ""]
                );
            }

            return dto.DTOToModel();
        }
    }
}