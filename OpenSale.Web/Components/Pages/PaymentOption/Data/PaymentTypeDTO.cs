using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;

public class PaymentTypeDTO : BaseDTO
{
    [Required(ErrorMessage = "Código é obrigatório.")]
    [Range(1, int.MaxValue, ErrorMessage = "Código deve ser maior que zero.")]
    public int Code { get; set; }

    [Required(ErrorMessage = "Descrição é obrigatória.")]
    [StringLength(200, ErrorMessage = "Descrição deve possuir no máximo 200 caracteres.")]
    public string Description { get; set; } = string.Empty;
}

public static class PaymentTypeMapper
{
    extension(PaymentType model)
    {
        public PaymentTypeDTO ShallowModelToDTO()
        {
            if (model is null)
                return new PaymentTypeDTO();

            return new PaymentTypeDTO
            {
                Id = model.Id,
                ShortId = model.ShortId,
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt,
                Code = model.Code,
                Description = model.Description
            };
        }

        public PaymentTypeDTO ModelToDTO()
        {
            return model.ShallowModelToDTO();
        }
    }

    extension(PaymentTypeDTO dto)
    {
        public PaymentType DTOToModel()
        {
            return new PaymentType
            {
                Id = dto.Id,
                Code = dto.Code,
                Description = dto.Description
            };
        }

        public Either<ValidationResult, PaymentType> ToDomain()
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