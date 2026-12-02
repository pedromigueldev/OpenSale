
using System.ComponentModel;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Components.Pages.Supplier.Data;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;
public interface ISupplierViewModel : INotifyPropertyChanged
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    IQueryable<SupplierDTO>? Entities { get; set; }
    ValueTask<GridItemsProviderResult<SupplierDTO>> GetDataAsync(GridItemsProviderRequest<SupplierDTO> request);
    Task<Either<bool, ErrorDomain>> DeleteAsync(SupplierDTO dto);
}