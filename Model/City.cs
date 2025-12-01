namespace OpenSale.Model;

public class City : BaseModel
{   
    public int FederalUnityCode {get;set;}
    public string UnityName { get; set; } = string.Empty;
    public int CityCode { get; set; }
    public string CityName { get; set; } = string.Empty;
    public virtual State State { get; set; } = null!;
}