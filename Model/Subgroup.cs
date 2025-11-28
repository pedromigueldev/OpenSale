using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.DTO;

namespace OpenSale.Model;

public class Subgroup : BaseModel
{
    public Guid GroupId { get; set; }
    public virtual Group Group { get; set; } = null!;
    public string Description { get; set; } = string.Empty;
}