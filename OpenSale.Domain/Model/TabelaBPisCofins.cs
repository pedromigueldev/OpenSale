
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CsvHelper.Configuration.Attributes;
using OpenSale.Domain.Dto;

namespace OpenSale.Domain.Model;

public enum TabelaBPisCofinsTipo {
    Entrada,
    Saida
}

public class TabelaBPisCofins
{
    [Key]
    [Column(TypeName = "varchar(2)")]
    public string Codigo { get; set; } = string.Empty;
    [StringLength(200)]
    public string Descricao { get; set; } = string.Empty;
    public TabelaBPisCofinsTipo Tipo { get; set; }
    
    public static TabelaBPisCofins DTOToModel(TabelaBPisCofinsDTO dto)
    {
        return new () {
            Codigo = dto.Codigo,
            Descricao = dto.Descricao,
            Tipo = dto.Tipo
        };
    }

    public static TabelaBPisCofinsDTO ModelToDTO(TabelaBPisCofins model)
    {
        return new ()
        {
            Codigo = model.Codigo.PadLeft(2, '0'),
            Descricao = model.Descricao,
            Tipo = model.Tipo
        };
    }

    public void SetFromDTO(TabelaBPisCofinsDTO dto)
    {
        Codigo = dto.Codigo.PadLeft(2, '0');
        Descricao = dto.Descricao;
        Tipo = dto.Tipo;
    }
}