
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.DTO;

namespace OpenSale.Model;

public class TableA : BaseModel, IBaseModel<TableADTO, TableA>
{
    [Column(TypeName = "varchar(1)")]
    public string Code { get; set; } = string.Empty;

    [StringLength(200)]
    public string Description { get; set; } = string.Empty;
    
    public static TableA DTOToModel(TableADTO dto)
    {
        return new () {
            Code = dto.Code,
            Description = dto.Description
        };
    }

    public static TableADTO ModelToDTO(TableA model)
    {
        return new ()
        {
            Code = model.Code.ToString().PadLeft(2),
            Description = model.Description
        };
    }

    public void SetFromDTO(TableADTO dto)
    {
        Code = dto.Code;
        Description = dto.Description;
    }
}