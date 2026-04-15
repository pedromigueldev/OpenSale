using OpenSale.DTO;

namespace OpenSale.Model;
public abstract record Base;
public record Filter<T>(Guid Id) : Base where T : BaseDTO;

public class QueryFilter
{
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? SortBy { get; set; } = "ShortId";
    public bool Desc { get; set; }
    public Base? HasFK { get; set; }
}