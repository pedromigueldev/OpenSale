using System.ComponentModel.DataAnnotations;
using OpenSale.Model;

namespace OpenSale.DTO;

public class ClienteDTO
{
    [Required(ErrorMessage = "O campo 'Documento' é obrigatório.")]
    [StringLength(20, ErrorMessage = "O campo 'Documento' deve ter no máximo 20 caracteres.")]
    public required string Documento { get; set; }

    [Required(ErrorMessage = "O campo 'Inscrição Estadual' é obrigatório.")]
    [StringLength(20, ErrorMessage = "O campo 'Inscrição Estadual' deve ter no máximo 20 caracteres.")]
    public required string InscricaoEstadual { get; set; }

    [Required(ErrorMessage = "O campo 'Razão Social' é obrigatório.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "O campo 'Razão Social' deve ter entre 2 e 200 caracteres.")]
    public required string RazaoSocial { get; set; }

    [Required(ErrorMessage = "O campo 'Nome Fantasia' é obrigatório.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "O campo 'Nome Fantasia' deve ter entre 2 e 200 caracteres.")]
    public required string NomeFantasia { get; set; }

    [Required(ErrorMessage = "O campo 'CEP' é obrigatório.")]
    [RegularExpression(@"^\d{5}-?\d{3}$", ErrorMessage = "O campo 'CEP' deve estar no formato 99999-999 ou 99999999.")]
    public required string CEP { get; set; }

    [Required(ErrorMessage = "O campo 'Logradouro' é obrigatório.")]
    [StringLength(200, ErrorMessage = "O campo 'Logradouro' deve ter no máximo 200 caracteres.")]
    public required string Logradouro { get; set; }

    [Required(ErrorMessage = "O campo 'Número' é obrigatório.")]
    [Range(1, long.MaxValue, ErrorMessage = "O campo 'Número' deve ser maior que zero.")]
    public long Numero { get; set; }

    [Required(ErrorMessage = "O campo 'Estado' é obrigatório.")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "O campo 'Estado' deve conter a sigla com 2 letras (ex: SP, RJ).")]
    public required string Estado { get; set; }

    [Required(ErrorMessage = "O campo 'Bairro' é obrigatório.")]
    [StringLength(100, ErrorMessage = "O campo 'Bairro' deve ter no máximo 100 caracteres.")]
    public required string Bairro { get; set; }

    [Required(ErrorMessage = "O campo 'Cidade' é obrigatório.")]
    [StringLength(100, ErrorMessage = "O campo 'Cidade' deve ter no máximo 100 caracteres.")]
    public required string Cidade { get; set; }

    [Required(ErrorMessage = "O campo 'Limite de Crédito' é obrigatório.")]
    [Range(0, double.MaxValue, ErrorMessage = "O campo 'Limite de Crédito' deve ser maior ou igual a zero.")]
    public decimal LimiteCredito { get; set; }

    [Required(ErrorMessage = "O campo 'Telefone' é obrigatório.")]
    [RegularExpression(@"^\(?\d{2}\)?\s?\d{4,5}-?\d{4}$", ErrorMessage = "O campo 'Telefone' deve estar no formato (99) 99999-9999.")]
    public required string Telefone { get; set; }

    [Required(ErrorMessage = "O campo 'Situação' é obrigatório.")]
    [RegularExpression(@"^(ATIVO|INATIVO)$", ErrorMessage = "O campo 'Situação' deve ser 'ATIVO' ou 'INATIVO'.")]
    public required string Situacao { get; set; }

    // Campos opcionais
    [RegularExpression(@"^\(?\d{2}\)?\s?\d{4,5}-?\d{4}$", ErrorMessage = "O campo 'WhatsApp' deve estar no formato (99) 99999-9999.")]
    public string? WhatsApp { get; set; }

    [StringLength(100, ErrorMessage = "O campo 'Responsável' deve ter no máximo 100 caracteres.")]
    public string? Responsavel { get; set; }

    [EmailAddress(ErrorMessage = "O campo 'E-mail' deve conter um endereço de e-mail válido.")]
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
