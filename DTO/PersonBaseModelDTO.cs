using System.ComponentModel.DataAnnotations;
using OpenSale.Model;

namespace OpenSale.DTO;

public abstract class PersonBaseModelDTO : BaseDTO
{
    public int ShortId { get; set; }
    
    [Required(ErrorMessage = "O campo 'Tipo de Pessoa' é obrigatório.")]
    public PersonType PersonType { get; set; }

    [Required(ErrorMessage = "O campo 'Documento' é obrigatório.")]
    [StringLength(20, ErrorMessage = "O campo 'Documento' deve ter no máximo 20 caracteres.")]
    public required string Document { get; set; }

    [Required(ErrorMessage = "O campo 'Inscrição Estadual' é obrigatório.")]
    [StringLength(20, ErrorMessage = "O campo 'Inscrição Estadual' deve ter no máximo 20 caracteres.")]
    public required string IERG { get; set; }

    [Required(ErrorMessage = "O campo 'Razão Social' é obrigatório.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "O campo 'Razão Social' deve ter entre 2 e 200 caracteres.")]
    public required string Name { get; set; }

    [Required(ErrorMessage = "O campo 'Nome Fantasia' é obrigatório.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "O campo 'Nome Fantasia' deve ter entre 2 e 200 caracteres.")]
    public required string ShortName { get; set; }

    [Required(ErrorMessage = "O campo 'CEP' é obrigatório.")]
    [RegularExpression(@"^\d{5}-?\d{3}$", ErrorMessage = "O campo 'CEP' deve estar no formato 99999-999 ou 99999999.")]
    public required string ZipCode { get; set; }

    [Required(ErrorMessage = "O campo 'Logradouro' é obrigatório.")]
    [StringLength(200, ErrorMessage = "O campo 'Logradouro' deve ter no máximo 200 caracteres.")]
    public required string StreetName { get; set; }

    [Required(ErrorMessage = "O campo 'Número' é obrigatório.")]
    [Range(1, long.MaxValue, ErrorMessage = "O campo 'Número' deve ser maior que zero.")]
    public int Number { get; set; }

    [Required(ErrorMessage = "O campo 'Bairro' é obrigatório.")]
    [StringLength(100, ErrorMessage = "O campo 'Bairro' deve ter no máximo 100 caracteres.")]
    public required string Neighborhood { get; set; }

    [Required(ErrorMessage = "O campo 'Estado' é obrigatório.")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "O campo 'Estado' deve conter a sigla com 2 letras (ex: SP, RJ).")]
    public required string State { get; set; }

    [Required(ErrorMessage = "O campo 'Cidade' é obrigatório.")]
    [StringLength(100, ErrorMessage = "O campo 'Cidade' deve ter no máximo 100 caracteres.")]
    public required string City { get; set; }

    [StringLength(100, ErrorMessage = "O campo 'País' deve ter no máximo 25 caracteres.")]
    public required string Country { get; set; }

    [Required(ErrorMessage = "O campo 'Telefone' é obrigatório.")]
    [RegularExpression(@"^\(?\d{2}\)?\s?\d{4,5}-?\d{4}$", ErrorMessage = "O campo 'Telefone' deve estar no formato (99) 99999-9999.")]
    public required string Phone { get; set; }

    [RegularExpression(@"^\(?\d{2}\)?\s?\d{4,5}-?\d{4}$", ErrorMessage = "O campo 'WhatsApp' deve estar no formato (99) 99999-9999.")]
    public required string Whatsapp { get; set; }

    [EmailAddress(ErrorMessage = "O campo 'E-mail' deve conter um endereço de e-mail válido.")]
    public required string Email { get; set; }
}