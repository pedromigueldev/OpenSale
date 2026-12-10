
namespace OpenSale.Web.Interfaces;
public interface IEntity
{
    Guid Id { get; set; }
    int ShortId { get; set; }
    DateTime CreatedAt { get; set; }
    DateTime UpdatedAt { get; set; }
}