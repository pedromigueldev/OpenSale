
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.Domain.Dto;

namespace OpenSale.Domain.Model;

public class TableB : BaseModel, IBaseModel<TableBDTO, TableB>
{
    [Column(TypeName = "varchar(2)")]
    public new string Id { get; set; } = string.Empty;
    [StringLength(200)]
    public string Description { get; set; } = string.Empty;
    
    public static TableB DTOToModel(TableBDTO dto)
    {
        if (dto.Code is null) throw new InvalidCastException("Cannot have table B without ID");

        return new () {
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            ShortId = dto.ShortId,
            Id = dto.Code,
            Description = dto.Description
        };
    }

    public static TableBDTO ModelToDTO(TableB model)
    {
        return new ()
        {
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            ShortId = model.ShortId,
            Code = model.Id.PadLeft(2, '0'),
            Description = model.Description
        };
    }

    public void SetFromDTO(TableBDTO dto)
    {
        Description = dto.Description;
    }
}