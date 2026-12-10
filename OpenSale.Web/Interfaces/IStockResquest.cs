using OpenSale.Web.DTO;
using OpenSale.Web.Services;

namespace OpenSale.Web.Interfaces;

public interface IStockResquest
{
    Task<Either<bool, ErrorDomain>> RefoudAsync(StockRequestDTO dto);
}