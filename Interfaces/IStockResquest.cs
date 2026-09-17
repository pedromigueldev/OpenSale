using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.Interfaces;

public interface IStockResquest
{
    Task<Either<bool, ErrorDomain>> RefoudAsync(StockRequestDTO dto);
}