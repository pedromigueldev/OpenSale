
using System.ComponentModel;
using OpenSale.Web.DTO;

namespace OpenSale.Web.Model;

public enum PersonType
{
    [Description("Pessoa física")]
    NaturalPerson,
    [Description("Pessoa jurídica")]
    LegalPerson
}

public abstract class PersonBaseModel : BaseModel
{
    public PersonType PersonType { get; set; }
    public string Document { get; set; } = string.Empty;
    public string IERG { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ShortName { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string StreetName { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
    public string Neighborhood { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string IbgeId { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Whatsapp { get; set; }
    public string? Email { get; set; }

    public void SetBaseModelFromDTO<T> (T client) where T : PersonBaseModelDTO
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
        Number = client.Number;
        PersonType = client.PersonType;
        State = client.State?.UnityShortName ?? "";
        CreatedAt = client.CreatedAt;
        UpdatedAt = client.UpdatedAt;
    }

    public static TDTO ToDTO<TDTO, TModel> (TModel model)
        where TDTO : PersonBaseModelDTO, new()
        where TModel : PersonBaseModel
    {
        if (model is null)
            return new ();
            
        return new TDTO ()
        {
            Id = model.Id,
            ShortId = model.ShortId,
            City = new ()
            {
                CityName = model.City
            },
            Country = model.Country,
            Document = model.Document,
            Email = model.Email,
            IERG = model.IERG,
            Name = model.Name,
            Neighborhood = model.Neighborhood,
            Phone = model.Phone,
            ShortName = model.ShortName,
            StreetName = model.StreetName,
            Whatsapp = model.Whatsapp,
            ZipCode = model.ZipCode,
            Number = model.Number,
            PersonType = model.PersonType,
            State = new Model.State ()
            {
                UnityShortName = model.State
            },
            CreatedAt = model.CreatedAt,
            UpdatedAt = model.UpdatedAt,
        };
    }

    public static TModel ToModel<TModel, TDTO> (TDTO dto)
        where TDTO : PersonBaseModelDTO
        where TModel : PersonBaseModel, new()
    {
        return new TModel ()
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
            Number = dto.Number,
            PersonType = dto.PersonType,
            State = dto.State?.UnityShortName ?? "",
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
        };
    }
}