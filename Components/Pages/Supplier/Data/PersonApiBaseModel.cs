
using System.ComponentModel.DataAnnotations;
using OpenSale.Model;

namespace OpenSale.DTO;

public record PersonApiBaseModel (
    [Required(ErrorMessage = "O campo 'Tipo de Pessoa' é obrigatório.")]
    PersonType PersonType,

    [StringLength(20, MinimumLength = 11, 
    ErrorMessage = "O campo 'Documento' deve ter entre 11 e 20 caracteres.")]
    string Document,

    [Required(ErrorMessage = "O campo 'Inscrição Estadual' é obrigatório.")]
    [StringLength(20, MinimumLength = 6, 
    ErrorMessage = "O campo 'Inscrição Estadual' deve ter entre 6 e no máximo 20 caracteres.")]
    string IERG,

    [Required(ErrorMessage = "O campo 'Razão Social' é obrigatório.")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "O campo 'Razão Social' deve ter entre 5 e 200 caracteres.")]
    string Name,

    [Required(ErrorMessage = "O campo 'Nome Fantasia' é obrigatório.")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "O campo 'Nome Fantasia' deve ter entre 5 e 200 caracteres.")]
    string ShortName,

    [Required(ErrorMessage = "O campo 'CEP' é obrigatório.")]
    [RegularExpression(@"^\d{5}-?\d{3}$", ErrorMessage = "O campo 'CEP' deve estar no formato 99999-999 ou 99999999.")]
    string ZipCode,

    [Required(ErrorMessage = "O campo 'Logradouro' é obrigatório.")]
    [StringLength(200, ErrorMessage = "O campo 'Logradouro' deve ter no máximo 200 caracteres.")]
    string StreetName,

    [Required(ErrorMessage = "O campo 'Número' é obrigatório.")]
    [StringLength(8, MinimumLength = 1, ErrorMessage = "O campo 'Número' deve ter entre 1 e 8 caracteres.")]
    string Number,

    [Required(ErrorMessage = "O campo 'Bairro' é obrigatório.")]
    [StringLength(100, ErrorMessage = "O campo 'Bairro' deve ter no máximo 100 caracteres.")]
    string Neighborhood,

    // [StringLength(2, MinimumLength = 2, ErrorMessage = "O campo 'Estado' deve conter a sigla com 2 letras (ex: SP, RJ).")]
    [Required(ErrorMessage = "O campo 'Estado' é obrigatório.")]
    Model.State? State,

    // [StringLength(100, ErrorMessage = "O campo 'Cidade' deve ter no máximo 100 caracteres.")]
    [Required(ErrorMessage = "O campo 'Cidade' é obrigatório.")]
    CityDTO? City,

    [StringLength(100, ErrorMessage = "O campo 'País' deve ter no máximo 25 caracteres.")]
    string Country,

    [Required(ErrorMessage = "O campo 'Telefone' é obrigatório.")]
    [RegularExpression(@"^\(?\d{2}\)?\s?\d{4,5}-?\d{4}$", ErrorMessage = "O campo 'Telefone' deve estar no formato (99) 99999-9999.")]
    string Phone,

    [RegularExpression(@"^\(?\d{2}\)?\s?\d{4,5}-?\d{4}$", ErrorMessage = "O campo 'WhatsApp' deve estar no formato (99) 99999-9999.")]
    string? Whatsapp,

    [EmailAddress(ErrorMessage = "O campo 'E-mail' deve conter um endereço de e-mail válido.")]
    string? Email
);