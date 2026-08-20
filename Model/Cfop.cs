using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OpenSale.DTO;
using OpenSale.Interfaces;

namespace OpenSale.Model;

public enum CfopType
{
    [Description("Entrada")]
    Entrada,
    [Description("Saída")]
    Saida,
    [Description("Desconhecido")]
    Desconhecido
}

public class Cfop : BaseModel
{
    [Key][Column("Codigo", TypeName = "char(4)")]
    public new string Id { get; set; } = "";

    [Column(TypeName = "varchar(300)")]
    public string Descricao { get; set; } = "";
    public CfopType Tipo => (string.IsNullOrEmpty(Id) || Id.Length < 1) switch
    {
        true => CfopType.Desconhecido,
        _ => Id[0].ToString() switch
        {
            "1" => CfopType.Entrada,
            "2" => CfopType.Entrada,
            "3" => CfopType.Entrada,
            "5" => CfopType.Saida,
            "6" => CfopType.Saida,
            "7" => CfopType.Saida,
            _ => CfopType.Desconhecido
        }
    };
    
    public void SetFromDTO(CfopDTO dto)
    {
        Id = dto.Codigo;
        Descricao = dto.Descricao;
        UpdatedAt = DateTime.UtcNow;
    }
}