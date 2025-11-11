using System.ComponentModel.DataAnnotations;
using OpenSale.Model;

namespace OpenSale.DTO;

public class NcmDTO
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O campo 'Código' é obrigatório.")]
    public required string Codigo { get; set; }

    public string? Ex { get; set; }

    [Required(ErrorMessage = "O campo 'Tipo' é obrigatório.")]
    public required string Tipo { get; set; }

    [Required(ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    public required string Descricao { get; set; }

    [Required(ErrorMessage = "O campo 'NacionalFederal' é obrigatório.")]
    public decimal NacionalFederal { get; set; }

    [Required(ErrorMessage = "O campo 'ImportadosFederal' é obrigatório.")]
    public decimal ImportadosFederal { get; set; }

    [Required(ErrorMessage = "O campo 'Estadual' é obrigatório.")]
    public decimal Estadual { get; set; }

    [Required(ErrorMessage = "O campo 'Municipal' é obrigatório.")]
    public decimal Municipal { get; set; }

    [Required(ErrorMessage = "O campo 'Vigência Início' é obrigatório.")]
    public DateTime VigenciaInicio { get; set; }

    public DateTime? VigenciaFim { get; set; }

    [Required(ErrorMessage = "O campo 'Chave' é obrigatório.")]
    public required string Chave { get; set; }

    [Required(ErrorMessage = "O campo 'Versão' é obrigatório.")]
    public required string Versao { get; set; }

    [Required(ErrorMessage = "O campo 'Fonte' é obrigatório.")]
    public required string Fonte { get; set; }

    public static Ncm ToModel(NcmDTO dto)
    {
        return Ncm.FromDTO(dto);
    }

    public static NcmDTO FromModel(Ncm model)
    {
        return Ncm.ToDTO(model);
    }
}
