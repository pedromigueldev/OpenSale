
namespace OpenSale.Model;

public class Cest : BaseModel
{
    public int CestId { get; set; }
    public string Description { get; set; } = string.Empty;
    public List<NCM> NCMs { get; set; } = [];
}