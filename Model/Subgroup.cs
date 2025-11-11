using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OpenSale.Model;

public class Subgroup
{
    [Key]
    public int Id { get; set; }
    public required string Nome { get; set; }
    [ForeignKey("GroupId")]
    public int GroupId { get; set; }
}