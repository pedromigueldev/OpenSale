using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.DTO;

namespace OpenSale.Model;

public class TaxClassification : BaseModel, IBaseModel<TaxClassificationDTO, TaxClassification>
{
    [ForeignKey("CST")]
    public Guid CSTId { get; set; }
    public virtual CST CST { get; set; } = default!;
    public string Description { get; set; } = string.Empty;
    [Range(0, 100)]
    public decimal TaxBaseReduction { get; set; }
    [Range(0, 100)]
    public decimal TaxRateReduction { get; set; }
    public TaxIndicator TaxIndicator { get; set; }
    public List<EletronicFiscalDocument> EletronicFiscalDocument { get; set; } = [];
    public static TaxClassification DTOToModel(TaxClassificationDTO dto)
    {
        return new TaxClassification
        {
            Id = dto.Id,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            CSTId = dto.CSTId,
            Description = dto.Description,
            TaxBaseReduction = dto.TaxBaseReduction,
            TaxRateReduction = dto.TaxRateReduction,
            TaxIndicator = dto.TaxIndicator,
            EletronicFiscalDocument = dto.EletronicFiscalDocument
        };
    }

    public static TaxClassificationDTO ModelToDTO(TaxClassification model)
    {
        var dto = new TaxClassificationDTO
        {
            Id = model.Id,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            ShortId = model.ShortId,
            CSTId = model.CSTId,
            Description = model.Description,
            TaxBaseReduction = model.TaxBaseReduction,
            TaxRateReduction = model.TaxRateReduction,
            TaxIndicator = model.TaxIndicator,
            EletronicFiscalDocument = model.EletronicFiscalDocument
        };

        if (model.CST != null)
        {
            dto.CST = CST.ModelToDTO(model.CST);
        }

        return dto;
    }

    public void SetFromDTO(TaxClassificationDTO dto)
    {
        CSTId = dto.CSTId;
        Description = dto.Description;
        TaxBaseReduction = dto.TaxBaseReduction;
        TaxRateReduction = dto.TaxRateReduction;
        TaxIndicator = dto.TaxIndicator;
        EletronicFiscalDocument = dto.EletronicFiscalDocument;
    }

    public static TaxClassificationDTO ShallowModelToDTO(TaxClassification model)
    {
        return new TaxClassificationDTO
        {
            Id = model.Id,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            ShortId = model.ShortId,
            CSTId = model.CSTId,
            Description = model.Description,
            TaxBaseReduction = model.TaxBaseReduction,
            TaxRateReduction = model.TaxRateReduction,
            TaxIndicator = model.TaxIndicator,
            EletronicFiscalDocument = model.EletronicFiscalDocument
        };
    }
}