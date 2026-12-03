
namespace OpenSale.Domain.Common;

public class CepResponse
{
    public required string Cep { get; set; }
    public required string State { get; set; }
    public required string City { get; set; }
    public required string Neighborhood { get; set; }
    public required string Street { get; set; }
    public required string Service { get; set; }
}
