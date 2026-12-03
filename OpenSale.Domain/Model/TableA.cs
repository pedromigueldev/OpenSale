
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.Domain.Dto;

namespace OpenSale.Domain.Model;

public class TableA : BaseModel, IBaseModel<TableADTO, TableA>
{
    [Column("Code", TypeName = "varchar(1)")]
    public new string Id { get; set; } = string.Empty;

    [StringLength(200)]
    public string Description { get; set; } = string.Empty;
    
    public static TableA DTOToModel(TableADTO dto)
    {
        if (dto.Code is null) throw new InvalidCastException("Cannot have table A without ID");

        return new () {
            Id = $"{dto.Code[0]}",
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            ShortId = dto.ShortId,
            Description = dto.Description,
        };
    }

    public static TableADTO ModelToDTO(TableA model)
    {
        return new ()
        {
            Code = model.Id,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            ShortId = model.ShortId,
            Description = model.Description
        };
    }

    public void SetFromDTO(TableADTO dto)
    {
        Description = dto.Description;
    }
}