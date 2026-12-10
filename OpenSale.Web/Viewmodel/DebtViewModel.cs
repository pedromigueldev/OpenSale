using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.ViewModel;

public class DebtViewModel (IService<DebtDTO> service, IDebtLiquidationService DebtLiquidationService) : IViewModel<DebtDTO>, IBatchAlter<DebtDTO, Debt, DebtFilter>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new () { ItemsPerPage = 10 };

    public Task<Either<DebtDTO, ErrorDomain>> CreateAsync(DebtDTO dto)
    {
        return service.CreateAsync(dto);
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(DebtDTO dto)
    {
        return service.DeleteAsync(dto);
    }

    public Task<Either<DebtDTO, ErrorDomain>> EditAsync(DebtDTO dto)
    {
        return service.UpdateAsync(dto);
    }

    public async ValueTask<GridItemsProviderResult<DebtDTO>> GetDataAsync(GridItemsProviderRequest<DebtDTO> request)
    {
         var baseQuery = await service.GetFilteredQueryableAsync(
            new Model.QueryFilter() { Search = SearchString }
        );

        return await baseQuery.Match(
            async iQueryable =>
            {
                var totalCount = await iQueryable.CountAsync();
                var entities = await iQueryable.ToListAsync();
                var entity = request.ApplySorting(entities.AsQueryable())
                    .Skip(request.StartIndex)
                    .Take(request.Count ?? Pagination.ItemsPerPage)
                    .ToList();

                return GridItemsProviderResult.From(entity, totalCount);
            },
            error => Task.FromResult(
                GridItemsProviderResult.From<DebtDTO>([], 0)
            )
        );
    }

    public Task<Either<DebtDTO, ErrorDomain>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<DebtDTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    // public async Task<Either<bool, Error>> LiquidateAsync(DebtLiquidationDTO request)
    // {
    //     if (service is DebtService debtService)
    //     {
    //         return await debtService.BulkLiquidateAsync(request);
    //     }
        
    //     return new Error(
    //         "DebtViewModel.Liquidate",
    //         "Serviço de débito não suporta liquidação em lote.");
    // }

    public async ValueTask<GridItemsProviderResult<DebtDTO>> GetFilteredDataAsync(GridItemsProviderRequest<Debt> request, DebtFilter filter)
    {
        var baseQuery = await DebtLiquidationService.GetFilteredQueryableAsync(
            new QueryFilter() { Search = "" }
        );

        return await baseQuery.Match(
            async iQueryable =>
            {
                if (filter.Supplier?.Id is Guid supplierId && supplierId != Guid.Empty)
                    iQueryable = iQueryable.Where(x => x.SupplierId == supplierId);

                if (filter.DueDate.HasValue)
                    iQueryable = iQueryable.Where(x => x.DueDate.CompareTo(filter.DueDate.Value.ToUniversalTime()) == 0);

                iQueryable = iQueryable.Where(x => x.Situation == filter.Situation.ToDebitSituation());

                var totalCount = await iQueryable.CountAsync();

                var items = await request
                    .ApplySorting(iQueryable)
                    .Skip(request.StartIndex)
                    .Take(request.Count ?? Pagination.ItemsPerPage)
                    .Select(e => e.ModelToDTO())
                    .ToListAsync();

                return GridItemsProviderResult.From(items, totalCount);
            },
            error => Task.FromResult(
                GridItemsProviderResult.From<DebtDTO>([], 0)
            )
        );
    }

    public async Task<Either<bool, ErrorDomain>> LiquidateAsync(DebtLiquidationDTO request)
    {
        var totalSelected = request.TotalSelectedForValidation;
        if (request.AmountToPay > totalSelected)
            return new ErrorDomain("DebtViewModel.Liquidate",
                $"Valor a pagar ({request.AmountToPay:C}) excede o total selecionado ({totalSelected:C}).");

        var result = await DebtLiquidationService.LiquidateSelectedAsync(request);

        return result.Match(
            debts => (Either<bool, ErrorDomain>)true,
            error => error
        );
    }
}