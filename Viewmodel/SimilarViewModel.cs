using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class SimilarViewModel(IService<SimilarDTO> service) : IViewModel<SimilarDTO>
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new PaginationState() { ItemsPerPage = 10 };

    public async Task<Either<SimilarDTO, ErrorDomain>> CreateAsync(SimilarDTO dto)
    {
        return await service.CreateAsync(dto);
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(SimilarDTO dto)
    {
        return await service.DeleteAsync(dto);
    }

    public async Task<Either<SimilarDTO, ErrorDomain>> EditAsync(SimilarDTO dto)
    {
        return await service.UpdateAsync(dto);
    }

    public async ValueTask<GridItemsProviderResult<SimilarDTO>> GetDataAsync(GridItemsProviderRequest<SimilarDTO> request)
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
                GridItemsProviderResult.From<SimilarDTO>([], 0)
            )
        );
    }

    public Task<Either<SimilarDTO, ErrorDomain>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<SimilarDTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }
}
