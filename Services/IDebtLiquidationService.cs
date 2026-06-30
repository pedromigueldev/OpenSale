// OpenSale.Services/IDebtLiquidationService.cs
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public interface IDebtLiquidationService
{
    Task<Either<List<DebtDTO>, Error>> LiquidateAllAsync(
        DebtFilter filter,
        DebtLiquidationDTO liquidationDTO);
    
    Task<Either<List<DebtDTO>, Error>> LiquidateSelectedAsync(DebtLiquidationDTO liquidationDTO);
    
    Task<Either<IQueryable<Debt>, Error>> GetFilteredQueryableAsync(QueryFilter filter);
}