using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Components.Pages.Store.Data;

namespace OpenSale.Web.DTO;

public class EncarteStoreDTO : BaseDTO, IValidatableObject
{
    [Required(ErrorMessage = "O campo 'Loja' é obrigatório.")]
    public Guid StoreId { get; set; }

    public StoreDTO? Store
    {
        get => field;
        set
        {
            field = value;
            if (value is not null)
                StoreId = value.Id;
            else
                StoreId = Guid.Empty;
        }
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StoreId == Guid.Empty)
        {
            yield return new ValidationResult(
                "A loja é obrigatória.",
                [nameof(StoreId)]
            );
        }
    }

    public void SetFromDTO(EncarteStoreDTO dto)
    {
        Id = dto.Id;
        ShortId = dto.ShortId;
        StoreId = dto.StoreId;
        Store = dto.Store;
        CreatedAt = dto.CreatedAt;
        UpdatedAt = dto.UpdatedAt;
    }

    public override bool Equals(object? obj)
    {
        return obj is EncarteStoreDTO other && Id == other.Id;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}
