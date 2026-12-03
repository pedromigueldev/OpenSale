namespace OpenSale.Domain.Model.CSV;

public class State
{   
    [CsvHelper.Configuration.Attributes.Index(0)]
    public int FederalUnityCode {get;set;}

    [CsvHelper.Configuration.Attributes.Index(1)]
    public string UnityName { get; set; } = string.Empty;

    [CsvHelper.Configuration.Attributes.Index(2)]
    public string UnityShortName { get; set; } = string.Empty;
}