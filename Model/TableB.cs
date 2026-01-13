
using System.ComponentModel.DataAnnotations;
using OpenSale.DTO;

namespace OpenSale.Model;

public class TableB : BaseModel, IBaseModel<TableBDTO, TableB>
{
    public int Code { get; set; }
    [StringLength(200)]
    public string Description { get; set; } = string.Empty;
    
    public static TableB DTOToModel(TableBDTO dto)
    {
        return new () {
            Code = int.TryParse(dto.Code, out int value) ? value : throw new InvalidCastException(),
            Description = dto.Description
        };
    }

    public static TableBDTO ModelToDTO(TableB model)
    {
        return new ()
        {
            Code = model.Code.ToString().PadLeft(3),
            Description = model.Description
        };
    }

    public void SetFromDTO(TableBDTO dto)
    {
        Code = int.TryParse(dto.Code, out int value) ? value : throw new InvalidCastException();
        Description = dto.Description;
    }
}