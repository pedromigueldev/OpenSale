using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.Model;
using OpenSale.DTO;

namespace OpenSale.Model;

public class Group
{
    public Guid SectionId { get; set; }
    public Section Section { get; set; } = null!;
    public string Description = String.Empty;
}