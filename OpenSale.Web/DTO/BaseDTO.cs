
using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Interfaces;

namespace OpenSale.Web.DTO;
public class BaseDTO : IEntity
{
    public Guid Id { get; set; }
    public int ShortId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public interface IBaseAPIDTO
{
    [Required]
    public Guid Id { get; init; }
};