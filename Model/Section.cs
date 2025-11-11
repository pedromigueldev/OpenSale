using System.ComponentModel.DataAnnotations;
using OpenSale.Model;

namespace OpenSale.Model;

public class Section
{
    [Key]
    public int Id { get; set; }
    public required string Nome { get; set; }
    public List<Group>? Groups { get; set; }

}