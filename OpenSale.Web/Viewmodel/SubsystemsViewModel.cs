
using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;
using OpenSale.Web.Services;


namespace OpenSale.Web.ViewModel;
public class SubsystemsViewModel (IService<SubsystemDTO> service) : IViewModel<SubsystemDTO>
{
    public string SearchString { get; set; } = "";
    public PaginationState Pagination { get; set; } = new ();

    public Task<Either<SubsystemDTO, ErrorDomain>> CreateAsync(SubsystemDTO dto)
    {
        return service.CreateAsync(dto);
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(SubsystemDTO dto)
    {
        return service.DeleteAsync(dto);
    }

    public Task<Either<SubsystemDTO, ErrorDomain>> EditAsync(SubsystemDTO dto)
    {
        return service.UpdateAsync(dto);
    }

    public async ValueTask<GridItemsProviderResult<SubsystemDTO>> GetDataAsync(GridItemsProviderRequest<SubsystemDTO> request)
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
                GridItemsProviderResult.From<SubsystemDTO>([], 0)
            )
        );
    }

    public Task<Either<SubsystemDTO, ErrorDomain>> LoadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<SubsystemDTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }
}