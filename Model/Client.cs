using System.ComponentModel.DataAnnotations;
using OpenSale.DTO;

namespace OpenSale.Model;
public enum Situacao
{
    ATIVO,
    INATIVO
}
public class Client
{
    [Key]
    public int Id { get; set; }
    public required string Documento { get; set; }
    public required string InscricaoEstadual { get; set; }
    public required string RazaoSocial { get; set; }
    public required string NomeFantasia { get; set; }
    public required string CEP { get; set; }
    public required string Logradouro { get; set; }
    public long Numero { get; set; }
    public required string Estado { get; set; }
    public required string Bairro { get; set; }
    public required string Cidade { get; set; }
    public decimal LimiteCredito { get; set; }
    public required string Telefone { get; set; }
    public Situacao Situacao { get; set; }

    // Campos opcionais
    public string? WhatsApp { get; set; }
    public string? Responsavel { get; set; }
    public string? Email { get; set; }

    public static Client FromDTO(ClienteDTO dto)
    {
        return new Client
        {
            Documento = dto.Documento,
            InscricaoEstadual = dto.InscricaoEstadual,
            RazaoSocial = dto.RazaoSocial,
            NomeFantasia = dto.NomeFantasia,
            CEP = dto.CEP,
            Logradouro = dto.Logradouro,
            Numero = dto.Numero,
            Estado = dto.Estado,
            Bairro = dto.Bairro,
            Cidade = dto.Cidade,
            LimiteCredito = dto.LimiteCredito,
            Telefone = dto.Telefone,
            Situacao = Enum.TryParse<Situacao>(dto.Situacao?.ToUpper(), out var sit)
                ? sit : Situacao.INATIVO,
            WhatsApp = dto.WhatsApp,
            Responsavel = dto.Responsavel,
            Email = dto.Email
        };
    }

    public static ClienteDTO ToDTO(Client model)
    {
        return new ClienteDTO
        {
            Documento = model.Documento,
            InscricaoEstadual = model.InscricaoEstadual,
            RazaoSocial = model.RazaoSocial,
            NomeFantasia = model.NomeFantasia,
            CEP = model.CEP,
            Logradouro = model.Logradouro,
            Numero = model.Numero,
            Estado = model.Estado,
            Bairro = model.Bairro,
            Cidade = model.Cidade,
            LimiteCredito = model.LimiteCredito,
            Telefone = model.Telefone,
            Situacao = model.Situacao.ToString(),
            WhatsApp = model.WhatsApp,
            Responsavel = model.Responsavel,
            Email = model.Email
        };
    }
}