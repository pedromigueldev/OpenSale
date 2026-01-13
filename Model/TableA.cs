
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.DTO;

namespace OpenSale.Model;

public class TableA : BaseModel, IBaseModel<TableADTO, TableA>
{
    public int Code { get; set; }
    [StringLength(200)]
    public string Description { get; set; } = string.Empty;
    
    public static TableA DTOToModel(TableADTO dto)
    {
        return new () {
            Code = int.TryParse(dto.Code, out int value) ? value : throw new InvalidCastException(),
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
        Code = int.TryParse(dto.Code, out int value) ? value : throw new InvalidCastException();
        Description = dto.Description;
    }
}