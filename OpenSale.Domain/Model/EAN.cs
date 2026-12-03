using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.Domain.Dto;

namespace OpenSale.Domain.Model;

public class EAN : BaseModel, IBaseModel<EANDTO, EAN>
{
    public string EANString { get; set; } = string.Empty;
    [ForeignKey("Product")]
    public Guid ProductId { get; set; }
    public virtual Product Product { get; set; } = null!;
    public decimal Factor { get; set; }
    public bool IsTaxValid { get; set; }

    public static EAN DTOToModel(EANDTO dto)
    {
        return new EAN
        {
            Id = dto.Id,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            EANString = dto.EANString,
            Factor = dto.Factor <= 0 ? 1 : dto.Factor,
            IsTaxValid = dto.IsTaxValid
        };
    }

    public static EANDTO ModelToDTO(EAN model)
    {
        return new EANDTO
        {
            Id = model.Id,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            ShortId = model.ShortId,
            EANString = model.EANString,
            Factor = model.Factor,
            IsTaxValid = model.IsTaxValid
        };
    }

    public void SetFromDTO(EANDTO dto)
    {
        EANString = dto.EANString;
        Factor = dto.Factor;
        IsTaxValid = dto.IsTaxValid;
    }
}
