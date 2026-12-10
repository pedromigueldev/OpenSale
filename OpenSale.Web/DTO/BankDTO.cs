using System.ComponentModel.DataAnnotations;
using LanguageExt;
using LanguageExt.UnsafeValueAccess;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;

public class BankDTO : BaseDTO, IValidatableObject
{
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";
    public bool IsActive { get; set; } = true;
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Name))
            yield return new ValidationResult("Nome do banco é obrigatório", new[] { nameof(Name) });

        if (string.IsNullOrWhiteSpace(Code))
            yield return new ValidationResult("Código do banco é obrigatório", new[] { nameof(Code) });
    }
}

public static class BankMapper
{
    public static BankDTO ShallowModelToDTO(this Bank model)
    {
        if (model is null)
            return new BankDTO();

        return new BankDTO
        {
            Id = model.Id,
            ShortId = model.ShortId,
            Name = model.Name,
            Code = model.Code,
            IsActive = model.IsActive,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt
        };
    }

    public static BankDTO ModelToDTO(this Bank model)
    {
        return model.ShallowModelToDTO();
    }

    public static Bank DTOToModel(this BankDTO dto)
    {
        return new Bank
        {
            Name = dto.Name,
            Code = dto.Code,
            IsActive = dto.IsActive
        };
    }

    public static Either<ValidationResult, Bank> ToDomain(this BankDTO dto)
    {
        var validationResults = new List<ValidationResult>();
        var context = new ValidationContext(dto);
        
        if (!Validator.TryValidateObject(dto, context, validationResults, true))
        {
            var firstError = validationResults.First();
            return new ValidationResult(
                firstError.MemberNames.FirstOrDefault() ?? "", 
                new[] { firstError.ErrorMessage ?? "" }
            );
        }

        return dto.DTOToModel();
    }

    // Factory methods for creating Bank DTOs
    public static BankDTO CreateBank(string name, string code, bool isActive = true)
    {
        return new BankDTO
        {
            Name = name,
            Code = code,
            IsActive = isActive
        };
    }
}