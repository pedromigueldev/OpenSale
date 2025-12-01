namespace OpenSale.Model;

public class QueryFilter
{
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? SortBy { get; set; } = "Id";
    public bool Desc { get; set; }
}