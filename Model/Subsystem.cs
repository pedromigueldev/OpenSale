using System.ComponentModel.DataAnnotations;

namespace OpenSale.Model;

public class Subsystem : BaseModel
{
    public string MachineName { get; set; } = string.Empty;
    public int StoreId { get; set; }
    public string? Description { get; set; }
    public string? Version { get; set; }
    public virtual Store? Store { get; set; } 
    public bool IsActive { get; set; } = false;
    public required Guid APIKey { get; set; }
}