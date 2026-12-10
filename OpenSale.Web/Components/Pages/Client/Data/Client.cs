using OpenSale.Web.Model;

namespace OpenSale.Web.Components.Pages.Client.Data;
public class Client : PersonBaseModel
{
    public string ContactName { get; set; } = string.Empty;
    public decimal CreditLimit { get; set; }
    public void FromDTO (ClientDTO client)
    {
        SetBaseModelFromDTO(client);
        ContactName = client.ContactName;
        CreditLimit = client.CreditLimit;
    }

    public static ClientDTO ToDTO (Client client)
    {
        var client1 = ToDTO<ClientDTO, Client>(client);
        client1.ContactName = client.ContactName;
        client1.CreditLimit = client.CreditLimit;
        return client1;
    }

    public static Client ToModel (ClientDTO dto)
    {
        var client1 = ToModel<Client, ClientDTO>(dto);
        client1.ContactName = dto.ContactName;
        client1.CreditLimit = dto.CreditLimit;
        return client1;
    }
}