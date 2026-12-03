using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using OpenSale.Domain.Dto;

namespace OpenSale.Domain.Model;

/// <summary>
/// Federal Tax entity for PIS/COFINS classification
/// Reusable classification associated with products via imposto_federal_id
/// </summary>
[Index(nameof(CstCofinsEntradaId))]
[Index(nameof(CstCofinsSaidaId))]
[Index(nameof(CstPisEntradaId))]
[Index(nameof(CstPisSaidaId))]
public class ImpostoFederal : BaseModel
{
    public string Descricao { get; set; } = "";

    [ForeignKey("TabelaBPisCofins")] public string CstPisSaidaId { get; set; } = "";

    [ForeignKey("TabelaBPisCofins")] public string CstPisEntradaId { get; set; } = "";

    [Column(TypeName = "numeric(7,4)")]
    public decimal AliqPisSaida { get; set; } = 0;

    [Column(TypeName = "numeric(7,4)")]
    public decimal AliqPisEntrada { get; set; } = 0;

    [ForeignKey("TabelaBPisCofins")]  public string CstCofinsSaidaId { get; set; } = "";

    [ForeignKey("TabelaBPisCofins")]  public string CstCofinsEntradaId { get; set; } = "";

    [Column(TypeName = "numeric(7,4)")]
    public decimal AliqCofinsSaida { get; set; } = 0;

    [Column(TypeName = "numeric(7,4)")]
    public decimal AliqCofinsEntrada { get; set; } = 0;


    public virtual TabelaBPisCofins? CstPisSaida { get; set; }
    public virtual TabelaBPisCofins? CstPisEntrada { get; set; }
    public virtual TabelaBPisCofins? CstCofinsSaida { get; set; }
    public virtual TabelaBPisCofins? CstCofinsEntrada { get; set; }

    // Navigation properties
    public virtual ICollection<Product>? Products { get; set; }

    /// <summary>
    /// Updates model properties from DTO
    /// </summary>
    public void SetFromDTO(ImpostoFederalDTO dto)
    {
        if (dto.CstPisSaidaId is not null)
            CstPisSaidaId = dto.CstPisSaidaId;

        if (dto.CstPisEntradaId is not null)
            CstPisEntradaId = dto.CstPisEntradaId;

        if (dto.CstCofinsSaidaId is not null)
            CstCofinsSaidaId = dto.CstCofinsSaidaId;

        if (dto.CstCofinsEntradaId is not null)
            CstCofinsEntradaId = dto.CstCofinsEntradaId;

        Descricao = dto.Descricao;
        AliqPisSaida = dto.AliqPisSaida;
        AliqPisEntrada = dto.AliqPisEntrada;
        AliqCofinsSaida = dto.AliqCofinsSaida;
        AliqCofinsEntrada = dto.AliqCofinsEntrada;
    }
}