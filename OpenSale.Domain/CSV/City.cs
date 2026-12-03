namespace OpenSale.Domain.Model.CSV;

public class City
{   
    [CsvHelper.Configuration.Attributes.Index(0)]
    public int FederalUnityCode {get;set;}
    
    [CsvHelper.Configuration.Attributes.Index(1)]
    public string UnityName { get; set; } = string.Empty;

    [CsvHelper.Configuration.Attributes.Index(2)]
    public int CityCode { get; set; }

    [CsvHelper.Configuration.Attributes.Index(3)]
    public string CityName { get; set; } = string.Empty;
}