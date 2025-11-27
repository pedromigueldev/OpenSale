using OpenSale.DTO;

namespace OpenSale.Model;

public class Client : PersonBaseModel
{
    public string ContactName { get; set; } = string.Empty;
    public decimal CreditLimit { get; set; }

    public void FromDTO (ClientDTO client)
    {
        Id = client.Id;
        ShortId = client.ShortId;
        City = client.City?.CityName ?? "";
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
        ContactName = client.ContactName;
        CreditLimit = client.CreditLimit;
        Number = client.Number;
        PersonType = client.PersonType;
        State = client.State?.UnityShortName ?? "";
        CreatedAt = client.CreatedAt;
        UpdatedAt = client.UpdatedAt;
    }
    public static ClientDTO ToDTO (Client client)
    {
        return new ClientDTO ()
        {
            Id = client.Id,
            ShortId = client.ShortId,
            City = new Model.City ()
            {
                CityName = client.City
            },
            Country = client.Country,
            Document = client.Document,
            Email = client.Email,
            IERG = client.IERG,
            Name = client.Name,
            Neighborhood = client.Neighborhood,
            Phone = client.Phone,
            ShortName = client.ShortName,
            StreetName = client.StreetName,
            Whatsapp = client.Whatsapp,
            ZipCode = client.ZipCode,
            ContactName = client.ContactName,
            CreditLimit = client.CreditLimit,
            Number = client.Number,
            PersonType = client.PersonType,
            State = new Model.State ()
            {
                UnityShortName = client.State
            },
            CreatedAt = client.CreatedAt,
            UpdatedAt = client.UpdatedAt,
        };
    }
    public static Client ToModel (ClientDTO dto)
    {
        return new Client ()
        {
            Id = dto.Id,
            ShortId = dto.ShortId,
            City = dto.City?.CityName ?? "",
            Country = dto.Country,
            Document = dto.Document,
            Email = dto.Email,
            IERG = dto.IERG,
            Name = dto.Name,
            Neighborhood = dto.Neighborhood,
            Phone = dto.Phone,
            ShortName = dto.ShortName,
            StreetName = dto.StreetName,
            Whatsapp = dto.Whatsapp,
            ZipCode = dto.ZipCode,
            ContactName = dto.ContactName,
            CreditLimit = dto.CreditLimit,
            Number = dto.Number,
            PersonType = dto.PersonType,
            State = dto.State?.UnityShortName ?? "",
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
        };
    }
}