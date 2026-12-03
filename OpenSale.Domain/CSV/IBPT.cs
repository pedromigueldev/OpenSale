
namespace OpenSale.Domain.Model.CSV;
public class NcmTax
{
    public string Codigo { get; set; } = string.Empty;
    public string Ex { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public decimal NacionalFederal { get; set; }
    public decimal ImportadosFederal { get; set; }
    public decimal Estadual { get; set; }
    public decimal Municipal { get; set; }
    public DateTime VigenciaInicio { get; set; }
    public DateTime VigenciaFim { get; set; }
    public string Chave { get; set; } = string.Empty;
    public string Versao { get; set; } = string.Empty;
    public string Fonte { get; set; } = string.Empty;
}