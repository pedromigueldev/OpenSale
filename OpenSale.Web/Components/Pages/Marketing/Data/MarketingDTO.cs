
using System.ComponentModel;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;

public enum EntityType
{
    [Description("Seção")]
    MarketingSection,
    [Description("Grupo")]
    MarketingGroup,
    [Description("Subgrupo")]
    MarketingSubgroup
}

public class MarketingDTO : BaseDTO
{
    public string Description { get; set; } = string.Empty;
    public EntityType Type { get; set; }
    public Guid ParentId { get; set; }
    public SectionDTO? Section { get; set; }
    public GroupDTO? Group { get; set;  }
    public SubgroupDTO? Subgroup { get; set; }
}