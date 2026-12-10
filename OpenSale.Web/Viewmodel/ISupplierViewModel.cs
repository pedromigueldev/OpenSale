
using System.ComponentModel;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Web.Components.Pages.Supplier.Data;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.ViewModel;
public interface ISupplierViewModel : INotifyPropertyChanged
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    IQueryable<SupplierDTO>? Entities { get; set; }
    ValueTask<GridItemsProviderResult<SupplierDTO>> GetDataAsync(GridItemsProviderRequest<SupplierDTO> request);
    Task<Either<bool, ErrorDomain>> DeleteAsync(SupplierDTO dto);
}