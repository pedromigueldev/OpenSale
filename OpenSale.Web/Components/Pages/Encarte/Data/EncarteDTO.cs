
using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Extensions;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;

public class EncarteDTO : BaseDTO, IValidatableObject
{
    public Status EncarteStatus { get; set; } = Status.PENDING;
    [Required(ErrorMessage = "O campo 'Data Início' é obrigatório.")]
    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    [Required(ErrorMessage = "O campo 'Data Fim' é obrigatório.")]
    public DateTime EndDate { get; set; } = DateTime.UtcNow;
    [StringLength(40, MinimumLength = 3, ErrorMessage = "A descrição deve ter entre 3 e 40 caracteres.")]
    public string Description { get; set; } = string.Empty;
    public List<EncarteStoreDTO> EncarteStores = [];
    public List<EncarteItemDTO> Items { get; set; } = [];
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate < StartDate)
        {
            yield return new ValidationResult(
                "A data fim deve ser maior ou igual que a data início.",
                [nameof(StartDate), nameof(EndDate)]
            );
        }

        if (EncarteStores.Count <= 0)
            yield return new ("É necessário ao menos uma loja", [nameof(EncarteStores)]);

        if (Items.Count <= 1)
            yield return new ("É necessário ao menos 2 item de encarte.", [nameof(Items)]);

        if (Items.Any(i => i.Price <= 0))
            yield return new ("Todos os itens devem ter preço diferente de 0.", [nameof(Items)]);
        
    }

    public static IEnumerable<ValidationResult> IsValid (EncarteDTO dto)
    {
        if (dto.EndDate < dto.StartDate)
        {
            yield return new ValidationResult(
                "A data fim deve ser maior ou igual que a data início.",
                [nameof(dto.StartDate), nameof(dto.EndDate)]
            );
        }

        if (dto.EncarteStores.Count <= 0)
            yield return new ("É necessário ao menos uma loja", [nameof(dto.EncarteStores)]);

        if (dto.Items.Count <= 1)
            yield return new ("É necessário ao menos 2 item de encarte.", [nameof(dto.Items)]);

        if (dto.Items.Any(i => i.Price <= 0))
            yield return new ("Todos os itens devem ter preço diferente de 0.", [nameof(dto.Items)]);
    }

    public void SetFromDTO(EncarteDTO dto)
    {
        Id = dto.Id;
        ShortId = dto.ShortId;
        StartDate = dto.StartDate;
        EndDate = dto.EndDate;
        Description = dto.Description;
        EncarteStatus = dto.EncarteStatus;
        EncarteStores = dto.EncarteStores;
        Items = dto.Items;
        CreatedAt = dto.CreatedAt;
        UpdatedAt = dto.UpdatedAt;
    }

    public override bool Equals(object? obj)
    {
        return obj is EncarteDTO other && Id == other.Id;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}