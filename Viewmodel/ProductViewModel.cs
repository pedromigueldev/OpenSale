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
        return await service.UpdateAsync(dto);
    }
    public async Task<Either<ProductDTO, Error>> EditVerifySimilarAsync(ProductDTO dto, List<StoreDTO> storesToChange)
    {
        if (!dto.SimilarId.HasValue || dto.SimilarId.Value == Guid.Empty || storesToChange == null || storesToChange.Count == 0)
            return await service.UpdateAsync(dto);
        var filteredPrices = dto.Prices.Where(p => storesToChange.Any(s => s.Id == p.StoreId)).ToList();
        var productStores = filteredPrices.Select(p => p.StoreId).Distinct().ToList();
        if (productStores is null || productStores.Count == 0) return new Error("Produto sem lojas associadas", "O produto deve ter pelo menos uma loja associada para mostrar os produtos similares.");
        var similar = await SearchAsync(new()
        {
            HasFK = dto.SimilarId.Value
        });

        return await similar.Match(
            async similars => {

                var similarResult = await ShowSimilarProductsDialogAsync(dto, productStores, [..similars]);
                return await similarResult.Match(
                    async alterSimilar =>
                    {
                        if(!alterSimilar.ApplyToSimilarProducts.HasValue) return new Error("Resultado inválido", "Operação cancelada.");
                        if (alterSimilar.ApplyToSimilarProducts.Value)
                        {
                            var batchResult = await BatchAlteringViewModel.ProductBatchEdit(similars, new()
                            {
                                Prices = [.. filteredPrices.Select(p =>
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
                        }
                        else
                        {
                            return await service.UpdateAsync(dto);
                        }
                    },
                    error => Task.FromResult<Either<ProductDTO, Error>>(new Error(error.Description, error.Description))
                );
            },
            error => Task.FromResult<Either<ProductDTO, Error>>(new Error("Erro ao buscar produtos similares.", error.Description))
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

    public async Task<Either<SimilarProductsResult, Error>> ShowSimilarProductsDialogAsync(ProductDTO product, List<Guid> storeIds, List<ProductDTO> similars)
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
            StoreIds = storeIds,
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