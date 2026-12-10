
using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.ViewModel;

public class PaymentViewModel (IService<PaymentDTO> service, IPaymentLiquidationService DebtLiquidationService) : IViewModel<PaymentDTO> , IBatchAlter<PaymentDTO, Payment, PaymentFilter>
{
    public string SearchString { get; set; } = "";
    public PaginationState Pagination { get; set; } = new () { ItemsPerPage = 10 };

    public Task<Either<PaymentDTO, ErrorDomain>> CreateAsync(PaymentDTO dto)
    {
        return service.CreateAsync(dto);
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(PaymentDTO dto)
    {
        return service.DeleteAsync(dto);
    }

    public Task<Either<PaymentDTO, ErrorDomain>> EditAsync(PaymentDTO dto)
    {
        return service.UpdateAsync(dto);
    }

    public async ValueTask<GridItemsProviderResult<PaymentDTO>> GetDataAsync(GridItemsProviderRequest<PaymentDTO> request)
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
                GridItemsProviderResult.From<PaymentDTO>([], 0)
            )
        );
    }

    public Task<Either<PaymentDTO, ErrorDomain>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<PaymentDTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public async ValueTask<GridItemsProviderResult<PaymentDTO>> GetFilteredDataAsync(GridItemsProviderRequest<Payment> request, PaymentFilter filter)
    {
        var baseQuery = await DebtLiquidationService.GetFilteredQueryableAsync(
            new QueryFilter() { Search = "" }
        );

        return await baseQuery.Match(
            async iQueryable =>
            {
                if (filter.Client?.Id is Guid ClientId && ClientId != Guid.Empty)
                    iQueryable = iQueryable.Where(x => x.ClientId == ClientId);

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
                GridItemsProviderResult.From<PaymentDTO>([], 0)
            )
        );
    }

    public async Task<Either<bool, ErrorDomain>> LiquidateAsync(PaymentLiquidationDTO request)
    {
        var totalSelected = request.TotalSelectedForValidation;
        if (request.AmountToReceive > totalSelected)
            return new ErrorDomain("DebtViewModel.Liquidate",
                $"Valor a pagar ({request.AmountToReceive:C}) excede o total selecionado ({totalSelected:C}).");

        var result = await DebtLiquidationService.LiquidateSelectedAsync(request);

        return result.Match(
            debts => (Either<bool, ErrorDomain>)true,
            error => error
        );
    }
}