using System.ComponentModel.DataAnnotations;
using OpenSale.Components.Pages.Store.Data;
using OpenSale.Extensions;
using OpenSale.Model;

namespace OpenSale.DTO;

public record StoreApiDTO(
    [NotEmptyGuid]
    Guid Id,
    [Required]
    [Range(1, 3)]
    int CRT,
    [Required]
    PersonApiBaseModel Person
);

public static partial class ApiMapper
{
    extension (StoreApiDTO api)
    {
        public StoreDTO ToDomainDTO()
        {
            return new ()
            {
                Id = api.Id,
                CRT = api.CRT,
             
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

    extension (StoreDTO dto)
    {
        public StoreApiDTO ToApiDTO() => new (
            Id: dto.Id,
            CRT: dto.CRT,
            Person: new (
                City: dto.City?.CityName ?? "",
                Country: dto.Country,
                Document: dto.Document,
                Email: dto.Email,
                IERG: dto.IERG,
                Name: dto.Name,
                Neighborhood: dto.Neighborhood,
                Number: dto.Number,
                PersonType: dto.PersonType,
                Phone: dto.Phone,
                ShortName: dto.ShortName,
                State: dto.State?.UnityShortName ?? "",
                StreetName: dto.StreetName,
                Whatsapp: dto.Whatsapp,
                ZipCode: dto.ZipCode
            )
        );
    }
}