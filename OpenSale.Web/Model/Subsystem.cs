using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Components.Pages.Store.Data;

namespace OpenSale.Web.Model;

public class Subsystem : BaseModel
{
    public string MachineName { get; set; } = string.Empty;
    public int StoreShortId { get; set; }
    public string? Description { get; set; }
    public string? Version { get; set; }
    public virtual Store? Store { get; set; } 
    public Guid StoreId { get; set; }
    public bool IsActive { get; set; } = false;
    public required Guid APIKey { get; set; }
}