
using OpenSale.Interfaces;

namespace OpenSale.DTO;
public class BaseDTO : IEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}