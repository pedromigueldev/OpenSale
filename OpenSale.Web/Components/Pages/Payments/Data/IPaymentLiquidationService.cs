// OpenSale.Web.Services/IDebtLiquidationService.cs
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public interface IPaymentLiquidationService
{
    Task<Either<List<PaymentDTO>, ErrorDomain>> LiquidateAllAsync(
        PaymentFilter filter,
        PaymentLiquidationDTO liquidationDTO);
    
    Task<Either<List<PaymentDTO>, ErrorDomain>> LiquidateSelectedAsync(PaymentLiquidationDTO liquidationDTO);
    
    Task<Either<IQueryable<Payment>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter);
}