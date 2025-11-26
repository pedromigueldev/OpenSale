using System.ComponentModel;
using System.Linq;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class ClientViewModel(IService<ClientDTO> ClientService, IToastService ToastService, NavigationManager Navigation) : IClientViewModel
{
    public PersonType? DocumentFilter {get;set;} = null;
    public string SearchString {get; set;} = string.Empty;
    public FluentDataGrid<ClientDTO> DataGrid { get; set; } = default!;
    public ClientDTO NewClient { get; set; } = new ClientDTO();
    public IQueryable<ClientDTO>? Clients { get; set; }
    public PaginationState Pagination { get; set; } = new PaginationState() { ItemsPerPage = 10 };

    public async ValueTask<GridItemsProviderResult<ClientDTO>> GetDataAsync(GridItemsProviderRequest<ClientDTO> request)
    {
        var baseQuery = await ClientService.GetFilteredQuerableAsync(
            new QueryFilter() { Search = SearchString }
        );

        var totalCount = baseQuery.Count();
        var clients = await baseQuery.ToListAsync();

        if (DocumentFilter is not null)
            clients = clients.Where(e => e.PersonType == DocumentFilter).ToList();

        var cli = request.ApplySorting(clients.AsQueryable())
            .Skip(request.StartIndex)
            .Take(request.Count ?? Pagination.ItemsPerPage)
            .ToList();

        return GridItemsProviderResult.From<ClientDTO>(cli, totalCount);
    }

    public async Task<bool> CreateClientsAsync()
    {
        var res = await ClientService.CreateAsync(NewClient);

        if (res is not null)
        {
            ToastService.ShowToast(
                ToastIntent.Success,
                "Cliente criado.",
                5000
            );
            Navigation.NavigateTo("/client");
        }
        else
        {
            ToastService.ShowToast(ToastIntent.Error, "Erro ao criar cliente.");
        }

        return res is not null;
    }
}