using OpenSale.Domain.Model;

namespace OpenSale.Domain.Common;

public abstract record Base(int Id);
public record Filter<T>(int Id) : Base(Id) where T : BaseModel;

public class QueryFilter
{
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? SortBy { get; set; }
    public bool Desc { get; set; }
    public List<Base> HasFKs { get; set; } = [];
}
