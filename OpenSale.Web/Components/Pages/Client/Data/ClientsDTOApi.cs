using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Components.Pages.Client.Data;
using OpenSale.Web.Extensions;

namespace OpenSale.Web.DTO;


public record ClientsDTOApi (
    [NotEmptyGuid]
    Guid Id,
    [StringLength(100, ErrorMessage = "O campo 'Responsável' deve ter no máximo 100 caracteres.")]
    string ContactName,

    [Required(ErrorMessage = "O campo 'Limite de Crédito' é obrigatório.")]
    [Range(0, double.MaxValue, ErrorMessage = "O campo 'Limite de Crédito' deve ser maior ou igual a zero.")]
    decimal CreditLimit,
    [Required]
    PersonApiBaseModel Person
);

public static class ClientsApiMapper {
    extension (ClientsDTOApi api)
    {
        public ClientDTO ToDomainDTO ()
        {
            return new ()
            {
                Id = api.Id,
                ContactName = api.ContactName,
                CreditLimit = api.CreditLimit,

                City = new CityDTO() { CityName = api.Person.City },
                Country = api.Person.Country,
                Document = api.Person.Document,
                Email = api.Person.Email,
                IERG = api.Person.IERG,
                Name = api.Person.Name,
                Neighborhood = api.Person.Neighborhood,
                Number = api.Person.Number,
                PersonType = api.Person.PersonType,
                Phone = api.Person.Phone,
                ShortName = api.Person.ShortName,
                State = new Model.State() { UnityShortName = api.Person.State },
                StreetName = api.Person.StreetName,
                Whatsapp = api.Person.Whatsapp,
                ZipCode = api.Person.ZipCode
            };
        }
    }

    extension (ClientDTO SupplierDTO)
    {
         public ClientsDTOApi ToApiDTO () => new (
                Id: SupplierDTO.Id,
                ContactName: SupplierDTO.ContactName,
                CreditLimit: SupplierDTO.CreditLimit,
                Person: new (
                    City: SupplierDTO.City?.CityName ?? "",
                    Country: SupplierDTO.Country,
                    Document: SupplierDTO.Document,
                    Email: SupplierDTO.Email,
                    IERG: SupplierDTO.IERG,
                    Name: SupplierDTO.Name,
                    Neighborhood: SupplierDTO.Neighborhood,
                    Number: SupplierDTO.Number,
                    PersonType: SupplierDTO.PersonType,
                    Phone: SupplierDTO.Phone,
                    ShortName: SupplierDTO.ShortName,
                    State: SupplierDTO.State?.UnityShortName ?? "",
                    StreetName: SupplierDTO.StreetName,
                    Whatsapp: SupplierDTO.Whatsapp,
                    ZipCode: SupplierDTO.ZipCode
                )
         );
    }
}