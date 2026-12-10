// OpenSale.Web.Services/IDebtLiquidationService.cs
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public interface IDebtLiquidationService
{
    Task<Either<List<DebtDTO>, ErrorDomain>> LiquidateAllAsync(
        DebtFilter filter,
        DebtLiquidationDTO liquidationDTO);
    
    Task<Either<List<DebtDTO>, ErrorDomain>> LiquidateSelectedAsync(DebtLiquidationDTO liquidationDTO);
    
    Task<Either<IQueryable<Debt>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter);
}