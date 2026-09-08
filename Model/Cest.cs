using System;
using System.ComponentModel.DataAnnotations;
using OpenSale.Components.Pages.NCM.Data;
using OpenSale.DTO;

namespace OpenSale.Model;

public class CEST : BaseModel, IBaseModel<CESTDTO, CEST>
{
    public int CestId { get; set; }
    public string Description { get; set; } = string.Empty;
    public List<NCM> NCMs { get; set; } = [];

    public string CestIdCode => CestId.ToString().PadLeft(7, '0');
    public static CEST DTOToModel(CESTDTO dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        return new CEST
        {
            Id = dto.Id,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            ShortId = dto.ShortId,
            CestId = dto.CestId,
            Description = dto.Description,
            // NCMs = [.. dto.NCMs.Select(NCM.DTOToModel)]
        };
    }

    public static CESTDTO ModelToDTO(CEST model)
    {
        ArgumentNullException.ThrowIfNull(model);
        
        return new CESTDTO
        {
            Id = model.Id,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            ShortId = model.ShortId,
            CestId = model.CestId,
            Description = model.Description,
            NCMs = [.. model.NCMs.Select(NCM.ModelToDTO)]
        };
    }
    public static CESTDTO ShallowModelToDTO(CEST model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new CESTDTO
        {
            Id = model.Id,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            ShortId = model.ShortId,
            CestId = model.CestId,
            Description = model.Description,
        };
    }

    public void SetFromDTO(CESTDTO dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        CestId = dto.CestId;
        Description = dto.Description;
    }
}