// OpenSale.Services/IDebtLiquidationService.cs
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public interface IPaymentLiquidationService
{
    Task<Either<List<PaymentDTO>, Error>> LiquidateAllAsync(
        PaymentFilter filter,
        PaymentLiquidationDTO liquidationDTO);
    
    Task<Either<List<PaymentDTO>, Error>> LiquidateSelectedAsync(PaymentLiquidationDTO liquidationDTO);
    
    Task<Either<IQueryable<Payment>, Error>> GetFilteredQueryableAsync(QueryFilter filter);
}