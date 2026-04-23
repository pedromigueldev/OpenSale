
using System.ComponentModel.DataAnnotations;
using OpenSale.Model;

namespace OpenSale.DTO;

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