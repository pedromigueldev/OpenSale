using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.Domain.Dto;

namespace OpenSale.Domain.Model;

public class CST : BaseModel, IBaseModel<CSTDTO, CST>
{
    [StringLength(3)]
    public string CSTCode { get; set; } = string.Empty;
    [StringLength(200)]
    public string Description { get; set; } = string.Empty;

    public string? TableAId { get; set; }
    public string? TableBId { get; set; }
    public virtual TableA? TableA { get; set; }
    public virtual TableB? TableB { get; set; }
    
    [NotMapped] public string CodeA => $"{TableA?.Id}";
    [NotMapped] public string CodeB => $"{TableB?.Id}";
    [NotMapped] public string Code =>
        $"{TableA?.Id}{TableB?.Id}";

    public static CST DTOToModel(CSTDTO dto)
    {
        var ta = dto.TableA is not null ? TableA.DTOToModel(dto.TableA) : throw new InvalidCastException("Tables A and B cannot be empty...");
        var tb = dto.TableB is not null ? TableB.DTOToModel(dto.TableB) : throw new InvalidCastException("Tables A and B cannot be empty...");

        return new CST
        {
            Id = dto.Id,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            CSTCode = dto.CSTCode,
            Description = dto.Description,
            TableAId = ta.Id,
            TableBId = tb.Id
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
            Description = model.Description,
            TableA = model.TableA is not null ? TableA.ModelToDTO(model.TableA) : null,
            TableB = model.TableB is not null ? TableB.ModelToDTO(model.TableB) : null,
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
            Description = model.Description,
            TableA = model.TableA is not null ? TableA.ModelToDTO(model.TableA) : null,
            TableB = model.TableB is not null ? TableB.ModelToDTO(model.TableB) : null,
        };
    }
}