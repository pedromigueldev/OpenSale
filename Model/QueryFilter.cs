namespace OpenSale.Model;

public class QueryFilter
{
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? SortBy { get; set; } = "ShortId";
    public bool Desc { get; set; }
    public Guid HasFK { get; set; }
}