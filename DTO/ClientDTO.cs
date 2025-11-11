using System.ComponentModel.DataAnnotations;
using OpenSale.Model;

namespace OpenSale.DTO;

public class ClienteDTO
{
    [Required]
    public required string Documento { get; set; }
    [Required]
    public required string InscricaoEstadual { get; set; }
    [Required]
    public required string RazaoSocial { get; set; }
    [Required]
    public required string NomeFantasia { get; set; }
    [Required]
    public required string CEP { get; set; }
    [Required]
    public required string Logradouro { get; set; }
    [Required]
    public long Numero { get; set; }
    [Required]
    public required string Estado { get; set; }
    [Required]
    public required string Bairro { get; set; }
    [Required]
    public required string Cidade { get; set; }
    [Required]
    public decimal LimiteCredito { get; set; }
    [Required]
    public required string Telefone { get; set; }
    [Required]
    public required string Situacao { get; set; }
    public string? WhatsApp { get; set; }
    public string? Responsavel { get; set; }
    [EmailAddress]
    public string? Email { get; set; }
    public static Client ToModel(ClienteDTO dto)
    {
        return Client.FromDTO(dto);
    }
    public static ClienteDTO FromModel(Client model)
    {
        return Client.ToDTO(model);
    }
}
