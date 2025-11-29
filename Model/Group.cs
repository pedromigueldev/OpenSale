using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.Model;
using OpenSale.DTO;

namespace OpenSale.Model;

public class Group : BaseModel
{
    public Guid SectionId { get; set; }
    public virtual Section Section { get; set; } = null!;
    public string Description { get; set; } = string.Empty;
}