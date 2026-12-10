using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.Web.DTO;

namespace OpenSale.Web.Model;

public class TaxClassification : BaseModel, IBaseModel<TaxClassificationDTO, TaxClassification>
{
    public string? TableAId { get; set; }
    public string? TableBId { get; set; }
    public virtual TableA? TableA { get; set; }
    public virtual TableB? TableB { get; set; }

    public string Description { get; set; } = string.Empty;
    [Range(0, 100)]
    public decimal TaxBaseReduction { get; set; }
    [Range(0, 100)]
    public decimal TaxRateReduction { get; set; }
    public TaxIndicator TaxIndicator { get; set; }
    public virtual List<EletronicFiscalDocument> EletronicFiscalDocument { get; set; } = [];
    public static TaxClassification DTOToModel(TaxClassificationDTO dto)
    {
        return new TaxClassification
        {
            Id = dto.Id,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            Description = dto.Description,
            TaxBaseReduction = dto.TaxBaseReduction,
            TaxRateReduction = dto.TaxRateReduction,
            TaxIndicator = dto.TaxIndicator,
            EletronicFiscalDocument = dto.EletronicFiscalDocument,
            TableAId = $"{dto.TableAId ?? 0}",
            TableBId = $"{dto.TableBId ?? 0}",
        };
    }

    public static TaxClassificationDTO ModelToDTO(TaxClassification model)
    {
        if (model.TableA == null || model.TableB == null) 
            throw new InvalidOperationException("Table A and B may not be null");
            
        var dto = new TaxClassificationDTO
        {
            Id = model.Id,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            ShortId = model.ShortId,
            Description = model.Description,
            TaxBaseReduction = model.TaxBaseReduction,
            TaxRateReduction = model.TaxRateReduction,
            TaxIndicator = model.TaxIndicator,
            EletronicFiscalDocument = model.EletronicFiscalDocument,
            TableADTO = TableA.ModelToDTO(model.TableA ?? new ()),
            TableBDTO = TableB.ModelToDTO(model.TableB ?? new ())
        };
        return dto;
    }

    public void SetFromDTO(TaxClassificationDTO dto)
    {
        if (!string.IsNullOrWhiteSpace($"{dto.TableAId}"))
            TableAId = $"{dto.TableAId}";

        if (!string.IsNullOrWhiteSpace($"{dto.TableBId}"))
            TableBId = $"{dto.TableBId}";

        Description = dto.Description;
        TaxBaseReduction = dto.TaxBaseReduction;
        TaxRateReduction = dto.TaxRateReduction;
        TaxIndicator = dto.TaxIndicator;
        EletronicFiscalDocument = dto.EletronicFiscalDocument;
        
    }
}