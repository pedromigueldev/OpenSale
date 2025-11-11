using System;
using System.ComponentModel.DataAnnotations;
using OpenSale.DTO;

namespace OpenSale.Model;

public class Ncm
{
    [Key]
    public int Id { get; set; }
    public required string Codigo { get; set; }
    public string? Ex { get; set; }
    public required string Tipo { get; set; }
    public required string Descricao { get; set; }
    public decimal NacionalFederal { get; set; }
    public decimal ImportadosFederal { get; set; }
    public decimal Estadual { get; set; }
    public decimal Municipal { get; set; }
    public DateTime VigenciaInicio { get; set; }
    public DateTime? VigenciaFim { get; set; }
    public required string Chave { get; set; }
    public required string Versao { get; set; }
    public required string Fonte { get; set; }
    public static Ncm FromDTO(NcmDTO dto)
    {
        return new Ncm
        {
            Id = dto.Id,
            Codigo = dto.Codigo,
            Ex = dto.Ex,
            Tipo = dto.Tipo,
            Descricao = dto.Descricao,
            NacionalFederal = dto.NacionalFederal,
            ImportadosFederal = dto.ImportadosFederal,
            Estadual = dto.Estadual,
            Municipal = dto.Municipal,
            VigenciaInicio = dto.VigenciaInicio,
            VigenciaFim = dto.VigenciaFim,
            Chave = dto.Chave,
            Versao = dto.Versao,
            Fonte = dto.Fonte
        };
    }
    public static NcmDTO ToDTO(Ncm model)
    {
        return new NcmDTO
        {
            Id = model.Id,
            Codigo = model.Codigo,
            Ex = model.Ex,
            Tipo = model.Tipo,
            Descricao = model.Descricao,
            NacionalFederal = model.NacionalFederal,
            ImportadosFederal = model.ImportadosFederal,
            Estadual = model.Estadual,
            Municipal = model.Municipal,
            VigenciaInicio = model.VigenciaInicio,
            VigenciaFim = model.VigenciaFim,
            Chave = model.Chave,
            Versao = model.Versao,
            Fonte = model.Fonte
        };
    }
}
