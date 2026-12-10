namespace OpenSale.Web.DTO;

public class PasskeyDTO
{
    public required string Name { get; set; }
    public byte[] CredentialId { get; set; } = [];
    public DateTimeOffset CreatedAt { get; set; }
}
