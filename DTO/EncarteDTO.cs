
using System.ComponentModel.DataAnnotations;

namespace OpenSale.DTO;

public class EncarteDTO : BaseDTO, IValidatableObject
{
    [Required(ErrorMessage = "O campo 'Data Início' é obrigatório.")]
    public DateTime StartDate { get; set; } = DateTime.Now;
    [Required(ErrorMessage = "O campo 'Data Fim' é obrigatório.")]
    public DateTime EndDate { get; set; }
    [StringLength(40, MinimumLength = 3, ErrorMessage = "A descrição deve ter entre 3 e 40 caracteres.")]
    public string Description { get; set; } = string.Empty;
    public Option<Guid> StoreId { get; set; }
    public Option<StoreDTO> Store
    {
        get => field;
        set
        {
            field = value;
            StoreId = value.Match(
                Some: v => Some(v.Id),
                None: () => None
            );
        }
    }

    public List<EncarteItemDTO> Items { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate <= StartDate)
        {
            yield return new ValidationResult(
                "A data fim deve ser maior que a data início.",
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
        StoreId = dto.StoreId;
        Store = dto.Store;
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