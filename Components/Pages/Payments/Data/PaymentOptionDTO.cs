using System.ComponentModel.DataAnnotations;
using OpenSale.Model;

namespace OpenSale.DTO;

public class PaymentOptionsDTO : BaseDTO, IValidatableObject
{
    [Required(ErrorMessage = "Descrição é obrigatória.")]
    [StringLength(30, MinimumLength = 15, ErrorMessage = "Descrição deve possuir entre 15 e 30 caracteres.")]
    public string Description { get; set; } = string.Empty;

    [StringLength(30, MinimumLength = 15, ErrorMessage = "Descrição NF deve possuir entre 15 e 30 caracteres.")]
    public string DescriptionNF { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tipo é obrigatório.")]
    public int Type { get; set; }

    public bool EnableChange { get; set; }

    public bool EnablePayment { get; set; }

    public bool EnableReceiving { get; set; }

    public bool EnableGenerateFinancials { get; set; }

    public bool EnableCheckLimit { get; set; }
    public bool Inactve { get; set; } = false;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Type == 99 && string.IsNullOrEmpty(DescriptionNF))
            yield return new ValidationResult("É necessário descrição NF para essa especie de pagamento.", [nameof(DescriptionNF)]);
        yield break;
    }
}

public static class PaymentOptionsMapper
{
    extension(PaymentOptions model)
    {
        public PaymentOptionsDTO ShallowModelToDTO()
        {
            if (model is null)
                return new PaymentOptionsDTO();

            return new PaymentOptionsDTO
            {
                Id = model.Id,
                ShortId = model.ShortId,
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt,
                Description = model.Description,
                DescriptionNF = model.DescriptionNF,
                Type = model.Type,
                EnableChange = model.EnableChange,
                EnablePayment = model.EnablePayment,
                EnableReceiving = model.EnableReceiving,
                EnableGenerateFinancials = model.EnableGenerateFinancials,
                EnableCheckLimit = model.EnableCheckLimit
            };
        }

        public PaymentOptionsDTO ModelToDTO()
        {
            if (model is null)
                return new PaymentOptionsDTO();

            return model.ShallowModelToDTO();
        }
    }

    extension(PaymentOptionsDTO dto)
    {
        public PaymentOptions DTOToModel()
        {
            return new PaymentOptions
            {
                Id = dto.Id,
                Description = dto.Description,
                DescriptionNF = dto.DescriptionNF,
                Type = dto.Type,
                EnableChange = dto.EnableChange,
                EnablePayment = dto.EnablePayment,
                EnableReceiving = dto.EnableReceiving,
                EnableGenerateFinancials = dto.EnableGenerateFinancials,
                EnableCheckLimit = dto.EnableCheckLimit
            };
        }

        public Either<ValidationResult, PaymentOptions> ToDomain()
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