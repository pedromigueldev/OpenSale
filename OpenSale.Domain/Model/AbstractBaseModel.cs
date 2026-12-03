using OpenSale.Domain.Common;

namespace OpenSale.Domain.Model;

public abstract record BaseModel
{
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Status Status { get; set; }
}
