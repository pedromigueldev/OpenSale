using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.DTO;

namespace OpenSale.Model;

public class TaxClassification : BaseModel, IBaseModel<TaxClassificationDTO, TaxClassification>
{
    [ForeignKey(nameof(TableA))]
    public Guid TableAId { get; set; }
    [ForeignKey(nameof(TableB))]
    public Guid TableBId { get; set; }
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
            TableAId = dto.TableAId,
            TableBId = dto.TableBId,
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
        if (dto.TableAId != Guid.Empty)
            TableAId = dto.TableAId;

        if (dto.TableBId != Guid.Empty)
            TableBId = dto.TableBId;

        Description = dto.Description;
        TaxBaseReduction = dto.TaxBaseReduction;
        TaxRateReduction = dto.TaxRateReduction;
        TaxIndicator = dto.TaxIndicator;
        EletronicFiscalDocument = dto.EletronicFiscalDocument;
        
    }
}