
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.DTO;

namespace OpenSale.Model;

public class TableB : BaseModel, IBaseModel<TableBDTO, TableB>
{
    [Column(TypeName = "varchar(2)")]
    public string Code { get; set; } = string.Empty;
    [StringLength(200)]
    public string Description { get; set; } = string.Empty;
    
    public static TableB DTOToModel(TableBDTO dto)
    {
        return new () {
            Id = dto.Id,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            ShortId = dto.ShortId,
            Code = dto.Code,
            Description = dto.Description
        };
    }

    public static TableBDTO ModelToDTO(TableB model)
    {
        return new ()
        {
            Id = model.Id,
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
            ShortId = model.ShortId,
            Code = model.Code.PadLeft(2, '0'),
            Description = model.Description
        };
    }

    public void SetFromDTO(TableBDTO dto)
    {
        Code = dto.Code.PadLeft(2, '0');
        Description = dto.Description;
    }
}