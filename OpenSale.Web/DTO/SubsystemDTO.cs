using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using OpenSale.Web.Components.Pages.Store.Data;
using OpenSale.Web.Context;
using OpenSale.Web.Extensions;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;

public partial class SubsystemPOST : IValidatableObject
{
    [Required(ErrorMessage = "Loja é obrigatório.")]
    public int StoreId { get; set; }

    [StringLength(500, ErrorMessage = "Descrição deve possuir no máximo 500 caracteres.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "MachineName é obrigatório.")]
    [StringLength(100, ErrorMessage = "Nome da máquina deve possuir no máximo 100 caracteres.")]
    public string MachineName { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Versão deve possuir no máximo 50 caracteres.")]
    public string? Version { get; set; }

    [NotEmptyGuid(ErrorMessage = "API Key é obrigatória.")]
    public required Guid APIKey { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var dbContext = validationContext.GetRequiredService<ApiContext>();

        if (dbContext is null)
        {
            yield return new ValidationResult("Validation failed due to internal error.", []);
            yield break;
        }

        if (!dbContext.Store.Any(e => StoreId.Equals(e.ShortId)))
            yield return new ValidationResult($"StoreId não encontrada: {StoreId}", [nameof(StoreId)]);

        if (dbContext.Subsystems.Any(e => e.StoreShortId == StoreId && e.IsActive))
            yield return new ValidationResult($"Subsistema com mesma versão já existe para esta loja: {StoreId}", [nameof(StoreId)]);
        
        // TODO: Validate that Name is unique per Store (business rule)

        if (!string.IsNullOrEmpty(Version) && !MyRegex().IsMatch(Version))
        {
            yield return new ValidationResult(
                "Versão deve seguir o formato semântico (ex: 1.0.0).",
                [nameof(Version)]
            );
        }
    }

    [GeneratedRegex(@"^\d+\.\d+\.\d+$", RegexOptions.Compiled | RegexOptions.CultureInvariant)]
    private static partial Regex MyRegex();
}


public partial class SubsystemDTO : BaseDTO, IValidatableObject
{
    [Required(ErrorMessage = "Loja é obrigatório.")]
    public int StoreShortId { get; set; }

    [StringLength(500, ErrorMessage = "Descrição deve possuir no máximo 500 caracteres.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "MachineName é obrigatório.")]
    [StringLength(100, ErrorMessage = "Nome da máquina deve possuir no máximo 100 caracteres.")]
    public string MachineName { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Versão deve possuir no máximo 50 caracteres.")]
    public string? Version { get; set; }

    [NotEmptyGuid(ErrorMessage = "API Key é obrigatória.")]
    public required Guid APIKey { get; set; }

    public bool? IsActive { get; set; } 

    public StoreDTO? Store { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var dbContext = validationContext.GetRequiredService<ApiContext>();

        if (dbContext is null)
        {
            yield return new ValidationResult("Validation failed due to internal error.", []);
            yield break;
        }

        if (!dbContext.Store.Any(e => StoreShortId.Equals(e.ShortId)))
            yield return new ValidationResult($"StoreId não encontrada: {StoreShortId}", [nameof(StoreShortId)]);

        if (dbContext.Subsystems.Any(e => e.StoreShortId == StoreShortId && e.IsActive))
            yield return new ValidationResult($"Subsistema com mesma versão já existe para esta loja: {StoreShortId}", [nameof(StoreShortId)]);
        
        // TODO: Validate that Name is unique per Store (business rule)

        if (!string.IsNullOrEmpty(Version) && !MyRegex().IsMatch(Version))
        {
            yield return new ValidationResult(
                "Versão deve seguir o formato semântico (ex: 1.0.0).",
                [nameof(Version)]
            );
        }
    }

    [GeneratedRegex(@"^\d+\.\d+\.\d+$", RegexOptions.Compiled | RegexOptions.CultureInvariant)]
    private static partial Regex MyRegex();
}

public static class SubsystemMapper
{
    extension(SubsystemPOST postDto)
    {
        public SubsystemDTO ToDTO()
        {
            return new SubsystemDTO
            {
                StoreShortId = postDto.StoreId,
                Description = postDto.Description,
                MachineName = postDto.MachineName,
                Version = postDto.Version,
                APIKey = postDto.APIKey,
                IsActive = false, 
            };
        }

        public Subsystem ToModel()
        {
            return new Subsystem
            {
                StoreShortId = postDto.StoreId,
                Description = postDto.Description,
                MachineName = postDto.MachineName,
                Version = postDto.Version,
                APIKey = postDto.APIKey,
                IsActive = false
            };
        }

        public SubsystemDTO ToDomain()
        {
            return postDto.ToDTO();
        }
    }

    extension(Subsystem model)
    {
        public SubsystemDTO ShallowModelToDTO()
        {
            if (model is null)
                throw new InvalidCastException("Null model is not permited...");

            return new SubsystemDTO
            {
                Id = model.Id,
                ShortId = model.ShortId,
                StoreShortId = model.StoreShortId,
                Description = model.Description,
                MachineName = model.MachineName,
                Version = model.Version,
                APIKey = model.APIKey,
                IsActive = model.IsActive,
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt
            };
        }

        public SubsystemDTO ModelToDTO()
        {
            if (model is null)
                throw new InvalidCastException("Null model is not permited...");

            var dto = model.ShallowModelToDTO();

            if (model.Store != null)
                dto.Store = Store.ModelToDTO(model.Store);

            return dto;
        }
    }

    extension(SubsystemDTO dto)
    {
        public Subsystem DTOToModel()
        {
            return new Subsystem
            {
                Id = dto.Id,
                StoreShortId = dto.StoreShortId,
                Description = dto.Description,
                MachineName = dto.MachineName,
                Version = dto.Version,
                APIKey = dto.APIKey,
                IsActive = dto.IsActive ?? false
            };
        }

        public Either<ValidationResult, Subsystem> ToDomain()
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