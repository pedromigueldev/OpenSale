namespace OpenSale.Domain.Model.CSV;

public class PisCofinsTable
{
    public string CST { get; set; } = string.Empty;
    [CsvHelper.Configuration.Attributes.Name("Descrição")] public string Descricao { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
}