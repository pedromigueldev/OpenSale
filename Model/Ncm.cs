using System;
using System.ComponentModel.DataAnnotations;
using OpenSale.DTO;

namespace OpenSale.Model;

public class NCM : BaseModel, IBaseModel<NcmDTO, NCM>
{
    public string NCMId { get; set; } = string.Empty;
    public int Exeption { get; set; }
    public int Type { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal FederalTaxRate { get; set; }
    public decimal StateTaxRate { get; set; }
    public decimal CityTaxRate { get; set; }
    public DateTime InitialTerm { get; set; }
    public DateTime EndTerm { get; set; }
    public string Serial { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Origin { get; set; } = string.Empty;
    public List<CEST> Cests { get; set; } = [];

    public static NCM DTOToModel(NcmDTO dto)
    {
        return new NCM
        {
            Id = dto.Id,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            NCMId = dto.NCMId,
            Exeption = dto.Exeption ?? 0,
            Type = dto.Type,
            Description = dto.Description,
            FederalTaxRate = dto.FederalTaxRate,
            StateTaxRate = dto.StateTaxRate,
            CityTaxRate = dto.CityTaxRate,
            InitialTerm = dto.InitialTerm ?? DateTime.Now,
            EndTerm = dto.EndTerm ?? DateTime.Now,
            Serial = dto.Serial,
            Version = dto.Version,
            Origin = dto.Origin
        };
    }

    public static NcmDTO ModelToDTO(NCM model)
    {
        return new NcmDTO
        {
            Id = model.Id,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            ShortId = model.ShortId,
            NCMId = model.NCMId,
            Exeption = model.Exeption,
            Type = model.Type,
            Description = model.Description,
            FederalTaxRate = model.FederalTaxRate,
            StateTaxRate = model.StateTaxRate,
            CityTaxRate = model.CityTaxRate,
            InitialTerm = model.InitialTerm,
            EndTerm = model.EndTerm,
            Serial = model.Serial,
            Version = model.Version,
            Origin = model.Origin,
            Cests = [.. model.Cests.Select(CEST.ShallowModelToDTO)]
        };
    }

    public void SetFromDTO(NcmDTO dto)
    {
        NCMId = dto.NCMId;
        Exeption = dto.Exeption ?? 0;
        Type = dto.Type;
        Description = dto.Description;
        FederalTaxRate = dto.FederalTaxRate;
        StateTaxRate = dto.StateTaxRate;
        CityTaxRate = dto.CityTaxRate;
        InitialTerm = dto.InitialTerm ?? DateTime.Now;
        EndTerm = dto.EndTerm ?? DateTime.Now;
        Serial = dto.Serial;
        Version = dto.Version;
        Origin = dto.Origin;
    }
}
