using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Components.Pages.PriceAltering.Components;
using OpenSale.Components.Pages.ProductBatchAltering.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class ProductViewModel(IService<ProductDTO> service, IDialogService DialogService, IProductBatchAlteringViewModel BatchAlteringViewModel) : IViewModel<ProductDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new PaginationState() { ItemsPerPage = 10 };

    public async Task<Either<ProductDTO, ErrorDomain>> CreateAsync(ProductDTO dto)
    {
        return await service.CreateAsync(dto);
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(ProductDTO dto)
    {
        return await service.DeleteAsync(dto);
    }

    private async Task<Either<ProductDTO, ErrorDomain>> UpdateSimilarRoutine(ProductDTO dto, ProductDTO loadedProduct)
    {
        var pricesAlteredTest = 
            from price in dto.Prices
            where !price.Equals(loadedProduct.Prices.FirstOrDefault(o => o.Id == price.Id))
            select new ProductPriceDTO()
            {
                StoreId = price.StoreId,
                Cost = price.Cost,
                Markup = price.Markup,
                SalePrice = price.SalePrice,
                MinQuantitySale2 = price.MinQuantitySale2,
                Markup2 = price.Markup2,
                SalePrice2 = price.SalePrice2,
                MinQuantitySale3 = price.MinQuantitySale3,
                Markup3 = price.Markup3,
                SalePrice3 = price.SalePrice3
            };

        var similarSearch = await SearchAsync(new() { HasFK = new Filter<SimilarDTO>(dto.SimilarId!.Value) });

        return await similarSearch.Match<Task<Either<ProductDTO, ErrorDomain>>>(
            async similars =>
            {
                var similarDialogResult = await ShowSimilarProductsDialogAsync([.. similars]);
                if (!similarDialogResult.ApplyToSimilarProducts.HasValue) return new ErrorDomain("Resultado inválido", "Operação cancelada.");
                if (similarDialogResult.ApplyToSimilarProducts.Value)
                {
                    var batchResult = await BatchAlteringViewModel.ProductBatchEdit(similars, new()
                    {
                        Prices = [.. pricesAlteredTest]
                    });

                    return await batchResult.Match<Task<Either<ProductDTO, ErrorDomain>>>(
                        async _ => await service.UpdateAsync(dto),
                        async error => new ErrorDomain("Erro ao alterar produtos similares.", error.Description)
                    );
                }
                else return await service.UpdateAsync(dto);
            },
            async error => new ErrorDomain("Erro ao buscar produtos similares.", error.Description)
        );
    }

    public async Task<Either<ProductDTO, ErrorDomain>> EditAsync(ProductDTO dto)
    {
        var loadResult = await LoadAsync(dto.ShortId);
        return await loadResult.Match<Task<Either<ProductDTO, ErrorDomain>>>(
            async loadedProduct => !dto.SimilarId.HasValue || dto.SimilarId.Value == Guid.Empty
                ? await service.UpdateAsync(dto)
                : await UpdateSimilarRoutine(dto, loadedProduct),
            async error => new ErrorDomain("Erro ao carregar produto para verificação de similares.", error.Description)
        );
    }

    public async ValueTask<GridItemsProviderResult<ProductDTO>> GetDataAsync(GridItemsProviderRequest<ProductDTO> request)
    {
        var baseQuery = await service.GetFilteredQueryableAsync(
            new QueryFilter() { Search = SearchString }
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
            async error => GridItemsProviderResult.From<ProductDTO>([], 0)
        );
    }

    public async Task<Either<ProductDTO, ErrorDomain>> LoadAsync(int id) => await service.GetByIdAsync(id);

    public async Task<Either<IEnumerable<ProductDTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
    {
        return await service.GetAllAsync(filter);
    }

    public async Task<SimilarProductsResult> ShowSimilarProductsDialogAsync(List<ProductDTO> similars)
    {
        DialogParameters parameters = new()
        {
            Title = $"Produtos Similares",
            TitleTypo = Typography.H2,
            Width = "500px",
            TrapFocus = true,
            Modal = true,
        };

        var dialogResult = new SimilarProductsResult
        {
            SimilarProducts = similars,
        };

        IDialogReference dialog = await DialogService.ShowDialogAsync<SimilarProductsDialog>(dialogResult, parameters);
        var result = await dialog.Result;

        if (!result.Cancelled && result.Data is SimilarProductsResult similarResult)
        {
            return similarResult;
        }

        return dialogResult;
    }
}