using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.Model;

namespace OpenSale.Model;

public class Group
{
    [Key]
    public int Id { get; set; }
    public required string Nome { get; set; }
    public List<Subgroup>? Subgroups { get; set; }

    [ForeignKey("SectionId")]
    public int SectionId { get; set; }
}