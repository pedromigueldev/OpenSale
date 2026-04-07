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

    public async Task<Either<ProductDTO, Error>> CreateAsync(ProductDTO dto)
    {
        return await service.CreateAsync(dto);
    }

    public async Task<Either<bool, Error>> DeleteAsync(ProductDTO dto)
    {
        return await service.DeleteAsync(dto);
    }

    public async Task<Either<ProductDTO, Error>> EditAsync(ProductDTO dto)
    {
        if (!dto.SimilarId.HasValue || dto.SimilarId.Value == Guid.Empty)
            return await service.UpdateAsync(dto);

        var productStores = dto.Prices.Select(p => p.StoreId).Distinct().ToList();
        if (productStores is null) return new Error("Produto sem lojas associadas", "O produto deve ter pelo menos uma loja associada para mostrar os produtos similares.");

        var similarResult = await ShowSimilarProductsDialogAsync(dto, productStores);

        return await similarResult.Match(
            async alterSimilar =>
            {
                if (alterSimilar.ApplyToSimilarProducts)
                {
                    var similar = await SearchAsync(new()
                    {
                        HasFK = dto.SimilarId.Value
                    });

                    return await similar.Match(
                        async similars =>
                        {
                            var batchResult = await BatchAlteringViewModel.ProductBatchEdit(similars, new()
                            {
                                Prices = [.. dto.Prices.Select(p =>
                                    new ProductPriceDTO()
                                    {
                                        StoreId = p.StoreId,
                                        Cost = p.Cost,
                                        Markup = p.Markup,
                                        SalePrice = p.SalePrice,
                                        MinQuantitySale2 = p.MinQuantitySale2,
                                        Markup2 = p.Markup2,
                                        SalePrice2 = p.SalePrice2,
                                        MinQuantitySale3 = p.MinQuantitySale3,
                                        Markup3 = p.Markup3,
                                        SalePrice3 = p.SalePrice3
                                    }
                                )]
                            });

                            return await batchResult.Match(
                                async _ => await service.UpdateAsync(dto),
                                error => Task.FromResult<Either<ProductDTO, Error>>(new Error("Erro ao alterar produtos similares.", error.Description))
                            );
                        },
                        error => Task.FromResult<Either<ProductDTO, Error>>(new Error("Erro ao verificar similares.", error.Description))
                    );
                }
                else
                {
                    return await service.UpdateAsync(dto);
                }
            },
            error => Task.FromResult<Either<ProductDTO, Error>>(new Error(error.Description, error.Description))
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

    public async Task<Either<ProductDTO, Error>> LoadAsync(int id) => await service.GetByIdAsync(id);

    public async Task<Either<IEnumerable<ProductDTO>, Error>> SearchAsync(QueryFilter filter)
    {
        return await service.GetAllAsync(filter);
    }

    public async Task<Either<SimilarProductsResult, Error>> ShowSimilarProductsDialogAsync(ProductDTO product, List<Guid> storeIds)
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
            ApplyToSimilarProducts = false,
            StoreIds = storeIds
        };

        // TODO: Load similar products based on product.SimilarId
        // For now, passing empty list - you'll implement the business logic later
        var similarProducts = new List<ProductDTO>();

        parameters.Add("SimilarProducts", similarProducts);

        IDialogReference dialog = await DialogService.ShowDialogAsync<SimilarProductsDialog>(dialogResult, parameters);
        var result = await dialog.Result;

        if (!result.Cancelled && result.Data is SimilarProductsResult similarResult)
        {
            return similarResult;
        }

        // User canceled - return result with ApplyToSimilarProducts = false
        return dialogResult;
    }
}