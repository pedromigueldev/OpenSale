// OpenSale.Services/IDebtLiquidationService.cs
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public interface IPaymentLiquidationService
{
    Task<Either<List<PaymentDTO>, ErrorDomain>> LiquidateAllAsync(
        PaymentFilter filter,
        PaymentLiquidationDTO liquidationDTO);
    
    Task<Either<List<PaymentDTO>, ErrorDomain>> LiquidateSelectedAsync(PaymentLiquidationDTO liquidationDTO);
    
    Task<Either<IQueryable<Payment>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter);
}