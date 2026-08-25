using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using OpenSale.Interfaces;

namespace OpenSale.Model;

[PrimaryKey(nameof(CestCodigo), nameof(NCMCodigo), nameof(NCMExcecao))]
public class NcmCest : IEntity
{
    public required string CestCodigo { get; set; }
    public required string NCMCodigo { get; set; }
    public required int NCMExcecao { get; set; }
    
    [ForeignKey(nameof(CestCodigo))]
    public virtual CEST CEST { get; set; } = null!;

    [ForeignKey(nameof(NCMCodigo) + "," + nameof(NCMExcecao))]
    public virtual NCM NCM { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Status Status { get; set; }
    public int Id { get; set; }
}