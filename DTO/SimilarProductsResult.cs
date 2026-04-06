namespace OpenSale.DTO;

public class SimilarProductsResult
{
    public bool ApplyToSimilarProducts { get; set; }
    public List<Guid> StoreIds { get; set; } = [];
}
