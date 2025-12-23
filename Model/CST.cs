using System.ComponentModel.DataAnnotations;
using OpenSale.DTO;

namespace OpenSale.Model;

public class CST : BaseModel, IBaseModel<CSTDTO, CST>
{
    [StringLength(4)]
    public string CSTCode { get; set; } = string.Empty;
    [StringLength(200)]
    public string Description { get; set; } = string.Empty;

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