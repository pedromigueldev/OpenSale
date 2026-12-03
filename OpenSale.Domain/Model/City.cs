using OpenSale.Domain.Dto;

namespace OpenSale.Domain.Model;

public class City : BaseModel, IBaseModel<CityDTO, City>
{   
    public int FederalUnityCode {get;set;}
    public string UnityName { get; set; } = string.Empty;
    public int CityCode { get; set; }
    public string CityName { get; set; } = string.Empty;
    public virtual State State { get; set; } = null!;

    public static City DTOToModel(CityDTO dto)
    {
        return new ()
        {
            Id = dto.Id,
            ShortId = dto.ShortId,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,

            CityCode = dto.CityCode,
            CityName = dto.CityName,
            FederalUnityCode = dto.FederalUnityCode,
            UnityName = dto.UnityName,
        };
    }

    public static CityDTO ModelToDTO(City model)
    {
        return new ()
        {
            Id = model.Id,
            ShortId = model.ShortId,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,

            CityCode = model.CityCode,
            CityName = model.CityName,
            FederalUnityCode = model.FederalUnityCode,
            UnityName = model.UnityName,
        };
    }

    public void SetFromDTO(CityDTO dto)
    {
        Id = dto.Id;
        ShortId = dto.ShortId;

        CityCode = dto.CityCode;
        CityName = dto.CityName;
        FederalUnityCode = dto.FederalUnityCode;
        UnityName = dto.UnityName;
    }
}