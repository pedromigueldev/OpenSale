namespace OpenSale.Domain.Model;

public class State : BaseModel
{
    public int FederalUnityCode {get;set;}
    public string UnityName { get; set; } = string.Empty;
    public string UnityShortName { get; set; } = string.Empty;
    public virtual List<City> Cities { get; set; } = [];
}