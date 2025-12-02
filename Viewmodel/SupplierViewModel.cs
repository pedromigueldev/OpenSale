using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class SupplierViewModel(IService<SupplierDTO> supplierService) : ISupplierViewModel
{
    public string SearchString
    {   get; set
        {
            field = value;
            OnPropertyChanged(nameof(SearchString));
        }
    } = string.Empty;
    public event PropertyChangedEventHandler? PropertyChanged;
    public IQueryable<SupplierDTO>? Clients { get; set; }
    public PaginationState Pagination { get; set; } = new PaginationState() { ItemsPerPage = 10 };
    public async ValueTask<GridItemsProviderResult<SupplierDTO>> GetDataAsync(GridItemsProviderRequest<SupplierDTO> request)
    {
        var baseQuery = await supplierService.GetFilteredQuerableAsync(
            new QueryFilter() { Search = SearchString }
        );

        return await baseQuery.Match(
            async iQueryable =>
            {
                var totalCount = await iQueryable.CountAsync();

                var clients = await iQueryable.ToListAsync();

                // if (DocumentFilter is not null)
                //     clients = clients.Where(e => e.PersonType == DocumentFilter).ToList();

                var cli = request.ApplySorting(clients.AsQueryable())
                    .Skip(request.StartIndex)
                    .Take(request.Count ?? Pagination.ItemsPerPage)
                    .ToList();

                return GridItemsProviderResult.From(cli, totalCount);
            },
            error => Task.FromResult(
                GridItemsProviderResult.From<SupplierDTO>([], 0)
            )
        );
    }
    public async Task<Either<bool, Error>> DeleteClientAsync(SupplierDTO dto) => await supplierService.DeleteAsync(dto.ShortId);
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null!)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}