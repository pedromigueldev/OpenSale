using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Components.Pages.CEST.Data;

public class Cest : BaseModel, IBaseModel<CestDto, Cest>
{
    public int CestId { get; set; }
    public string Description { get; set; } = string.Empty;
    public List<NCM.Data.NCM> NCMs { get; set; } = [];

    public string CestIdCode => CestId.ToString().PadLeft(7, '0');
    public static Cest DTOToModel(CestDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        return new Cest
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

    public static CestDto ModelToDTO(Cest model)
    {
        ArgumentNullException.ThrowIfNull(model);
        
        return new CestDto
        {
            Id = model.Id,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            ShortId = model.ShortId,
            CestId = model.CestId,
            Description = model.Description,
            NCMs = [.. model.NCMs.Select(NCM.Data.NCM.ModelToDTO)]
        };
    }
    public static CestDto ShallowModelToDTO(Cest model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return new CestDto
        {
            Id = model.Id,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            ShortId = model.ShortId,
            CestId = model.CestId,
            Description = model.Description,
        };
    }

    public void SetFromDTO(CestDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        CestId = dto.CestId;
        Description = dto.Description;
    }
}