using System.ComponentModel.DataAnnotations;
using OpenSale.Web.Components.Pages.Supplier.Data;
using OpenSale.Web.Extensions;

namespace OpenSale.Web.DTO;

public record SupplierDTOApi (
    [NotEmptyGuid]
    Guid Id,
    [Required(ErrorMessage = "O campo 'Optante' é obrigatório.")]
    TaxType TaxType,
    [Required(ErrorMessage = "O campo 'Transportadora' é obrigatório.")]
    bool IsTransportCompany,
    [Required]
    PersonApiBaseModel Person
);

public static class SupplierApiMapper {
    extension (SupplierDTOApi api)
    {
        public SupplierDTO ToDomainDTO ()
        {
            return new ()
            {
                Id = api.Id,
                TaxType = api.TaxType,
                IsTransportCompany = api.IsTransportCompany,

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

    extension (SupplierDTO SupplierDTO)
    {
         public SupplierDTOApi ToApiDTO () => new (
                Id: SupplierDTO.Id,
                TaxType: SupplierDTO.TaxType,
                IsTransportCompany: SupplierDTO.IsTransportCompany,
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