using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.DTO;

namespace OpenSale.Model;

public class CST : BaseModel, IBaseModel<CSTDTO, CST>
{
    [StringLength(2)]
    public string CSTCode { get; set; } = string.Empty;
    [StringLength(200)]
    public string Description { get; set; } = string.Empty;

    public TableA? TableA { get; set; } = null!;
    public TableB? TableB { get; set; } = null!;
    [NotMapped] public string CodeA => $"{TableA?.Code}";
    [NotMapped] public string CodeB => $"{TableB?.Code}";
    [NotMapped] public string Code =>
        $"{TableA?.Code}{TableB?.Code}";

    public static CST DTOToModel(CSTDTO dto)
    {
        return new CST
        {
            Id = dto.Id,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            CSTCode = dto.CSTCode,
            Description = dto.Description
        };
    }

    public static CSTDTO ModelToDTO(CST model)
    {
        return new CSTDTO
        {
            Id = model.Id,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            ShortId = model.ShortId,
            CSTCode = model.CSTCode,
            Description = model.Description
        };
    }

    public void SetFromDTO(CSTDTO dto)
    {
        CSTCode = dto.CSTCode;
        Description = dto.Description;
    }

    public static CSTDTO ShallowModelToDTO(CST model)
    {
        return new CSTDTO
        {
            Id = model.Id,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            ShortId = model.ShortId,
            CSTCode = model.CSTCode,
            Description = model.Description
        };
    }
}