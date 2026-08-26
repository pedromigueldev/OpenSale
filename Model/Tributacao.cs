using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using OpenSale.DTO;

namespace OpenSale.Model;

public class Tributacao : BaseModel
{
    [Column(TypeName = "text")]
    public string Descricao { get; set; } = "";
    [ForeignKey("tabela_a")] public string TabelaASaidaId { get; set; } = "0";
    [ForeignKey("tabela_a")] public string TabelaAEntradaId { get; set; } = "0";
    [ForeignKey("tabela_b")] public string TabelaBSaidaId { get; set; } = "0";
    [ForeignKey("tabela_b")] public string TabelaBEntradaId { get; set; } = "0";

    public virtual TableA? TabelaASaida { get; set; }
    public virtual TableA? TabelaAEntrada { get; set; }
    public virtual TableB? TabelaBSaida { get; set; }
    public virtual TableB? TabelaBEntrada { get; set; }
    
    [Column(TypeName = "numeric(7,4)")]
    public decimal AliquotaSaida { get; set; } = 0;
    
    [Column(TypeName = "numeric(7,4)")]
    public decimal AliquotaEntrada { get; set; } = 0;
    
    [ForeignKey("cfop")] public string CfopSaidaId { get; set; } = "";
    [ForeignKey("cfop")] public string CfopEntradaId { get; set; } = "";
    public virtual Cfop? CfopSaida { get; set; }
    public virtual Cfop? CfopEntrada { get; set; }
    
    [Column(TypeName = "varchar(4)")]
    public string CsosnSaida { get; set; } = "";
    
    [Column(TypeName = "varchar(4)")]
    public string CsosnEntrada { get; set; } = "";
    
    [Column(TypeName = "numeric(7,4)")]
    public decimal AliquotaReducaoSaida { get; set; } = 0;
    
    [Column(TypeName = "numeric(7,4)")]
    public decimal AliquotaReducaoEntrada { get; set; } = 0;
    
    public virtual ICollection<Product>? Products { get; set; }
    
    public void SetFromDTO(TributacaoDTO dto)
    {
        Descricao = dto.Descricao;
        if (dto.TabelaASaidaId is not null && dto.TabelaASaidaId != 0)
            TabelaASaidaId = $"{dto.TabelaASaidaId}";
        if (dto.TabelaAEntradaId is not null && dto.TabelaAEntradaId != 0)
            TabelaAEntradaId = $"{dto.TabelaAEntradaId}";
        if (dto.TabelaBSaidaId is not null && dto.TabelaBSaidaId != 0)
            TabelaBSaidaId = $"{dto.TabelaBSaidaId}";
        if (dto.TabelaBEntradaId is not null && dto.TabelaBEntradaId != 0)
            TabelaBEntradaId = $"{dto.TabelaBEntradaId}";

        if (!string.IsNullOrEmpty(CfopSaidaId))
            CfopSaidaId = dto.CfopSaidaId!;

        if (!string.IsNullOrEmpty(CfopEntradaId))
            CfopEntradaId = dto.CfopEntradaId!;

        AliquotaSaida = dto.AliquotaSaida;
        AliquotaEntrada = dto.AliquotaEntrada;
        CsosnSaida = dto.CsosnSaida;
        CsosnEntrada = dto.CsosnEntrada;
        AliquotaReducaoSaida = dto.AliquotaReducaoSaida;
        AliquotaReducaoEntrada = dto.AliquotaReducaoEntrada;
        UpdatedAt = DateTime.UtcNow;
    }
}