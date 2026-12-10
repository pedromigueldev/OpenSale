using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Extensions;
using OpenSale.Web.Model;

namespace OpenSale.Web.DTO;

public abstract class PersonBaseModelDTO : BaseDTO, IValidatableObject
{
    [Required(ErrorMessage = "O campo 'Tipo de Pessoa' é obrigatório.")]
    public PersonType PersonType { get; set; }

    [StringLength(20, MinimumLength = 11, 
    ErrorMessage = "O campo 'Documento' deve ter entre 11 e 20 caracteres.")]
    public string Document { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo 'Inscrição Estadual' é obrigatório.")]
    [StringLength(20, MinimumLength = 6, 
    ErrorMessage = "O campo 'Inscrição Estadual' deve ter entre 6 e no máximo 20 caracteres.")]
    public string IERG { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo 'Razão Social' é obrigatório.")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "O campo 'Razão Social' deve ter entre 5 e 200 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo 'Nome Fantasia' é obrigatório.")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "O campo 'Nome Fantasia' deve ter entre 5 e 200 caracteres.")]
    public string ShortName { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo 'CEP' é obrigatório.")]
    [RegularExpression(@"^\d{5}-?\d{3}$", ErrorMessage = "O campo 'CEP' deve estar no formato 99999-999 ou 99999999.")]
    public string ZipCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo 'Logradouro' é obrigatório.")]
    [StringLength(200, ErrorMessage = "O campo 'Logradouro' deve ter no máximo 200 caracteres.")]
    public string StreetName { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo 'Número' é obrigatório.")]
    [StringLength(8, MinimumLength = 1, ErrorMessage = "O campo 'Número' deve ter entre 1 e 8 caracteres.")]
    public string Number { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo 'Bairro' é obrigatório.")]
    [StringLength(100, ErrorMessage = "O campo 'Bairro' deve ter no máximo 100 caracteres.")]
    public string Neighborhood { get; set; } = string.Empty;

    // [StringLength(2, MinimumLength = 2, ErrorMessage = "O campo 'Estado' deve conter a sigla com 2 letras (ex: SP, RJ).")]
    [Required(ErrorMessage = "O campo 'Estado' é obrigatório.")]
    public Model.State? State { get; set; }

    // [StringLength(100, ErrorMessage = "O campo 'Cidade' deve ter no máximo 100 caracteres.")]
    [Required(ErrorMessage = "O campo 'Cidade' é obrigatório.")]
    public CityDTO? City { get; set; }

    [StringLength(100, ErrorMessage = "O campo 'País' deve ter no máximo 25 caracteres.")]
    public string Country { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo 'Telefone' é obrigatório.")]
    [RegularExpression(@"^\(?\d{2}\)?\s?\d{4,5}-?\d{4}$", ErrorMessage = "O campo 'Telefone' deve estar no formato (99) 99999-9999.")]
    public string Phone { get; set; } = string.Empty;

    [RegularExpression(@"^\(?\d{2}\)?\s?\d{4,5}-?\d{4}$", ErrorMessage = "O campo 'WhatsApp' deve estar no formato (99) 99999-9999.")]
    public string? Whatsapp { get; set; }

    [EmailAddress(ErrorMessage = "O campo 'E-mail' deve conter um endereço de e-mail válido.")]
    public string? Email { get; set; }

    public void SetBaseModelFromDTO<T> (T client) where T : PersonBaseModelDTO
    {
        Id = client.Id;
        ShortId = client.ShortId;
        City = client.City;
        Country = client.Country;
        Document = client.Document;
        Email = client.Email;
        IERG = client.IERG;
        Name = client.Name;
        Neighborhood = client.Neighborhood;
        Phone = client.Phone;
        ShortName = client.ShortName;
        StreetName = client.StreetName;
        Whatsapp = client.Whatsapp;
        ZipCode = client.ZipCode;
        Number = client.Number;
        PersonType = client.PersonType;
        State = client.State;
        CreatedAt = client.CreatedAt;
        UpdatedAt = client.UpdatedAt;
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        switch (PersonType)
        {
            case PersonType.NaturalPerson:
                if (!DocumentValidatorAttribute.IsValidCPF(Document))
                {
                    yield return new ValidationResult(
                        "O campo 'Documento' deve conter um CPF válido.",
                        [nameof(Document)]);
                }
                break;

            case PersonType.LegalPerson:
                if (!DocumentValidatorAttribute.IsValidCNPJ(Document))
                {
                    yield return new ValidationResult(
                        "O campo 'Documento' deve conter um CNPJ válido.",
                        [nameof(Document)]);
                }
                break;
        }
    }

}