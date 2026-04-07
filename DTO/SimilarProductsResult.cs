namespace OpenSale.DTO;

public class SimilarProductsResult
{
    public bool? ApplyToSimilarProducts { get; set; } = null;
    public List<Guid> StoreIds { get; set; } = [];

    public List<ProductDTO> SimilarProducts { get; set; } = [];
}
