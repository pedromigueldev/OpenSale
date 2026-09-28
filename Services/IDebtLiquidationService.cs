// OpenSale.Services/IDebtLiquidationService.cs
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public interface IDebtLiquidationService
{
    Task<Either<List<DebtDTO>, ErrorDomain>> LiquidateAllAsync(
        DebtFilter filter,
        DebtLiquidationDTO liquidationDTO);
    
    Task<Either<List<DebtDTO>, ErrorDomain>> LiquidateSelectedAsync(DebtLiquidationDTO liquidationDTO);
    
    Task<Either<IQueryable<Debt>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter);
}