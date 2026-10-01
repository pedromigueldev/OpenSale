
using System.ComponentModel.DataAnnotations;
using OpenSale.Extensions;
using OpenSale.Interfaces;

namespace OpenSale.DTO;
public class BaseDTO : IEntity
{
    public Guid Id { get; set; }
    public int ShortId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public record IBaseAPIDTO (Guid Id )
{
    [NotEmptyGuid]
    public Guid Id { get; init; }
};