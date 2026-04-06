using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Components.Pages.PriceAltering.Components;
using OpenSale.Components.Pages.ProductBatchAltering.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class ProductViewModel(IService<ProductDTO> service, IDialogService DialogService) : IViewModel<ProductDTO>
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
        DialogParameters parameters = new() {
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