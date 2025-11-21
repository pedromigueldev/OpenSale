using System.ComponentModel;
using System.Linq;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class ClientViewModel(IService<ClientDTO> clientService, IToastService toastService, NavigationManager Navigation) : IClientViewModel
{
    public FluentDataGrid<ClientDTO> DataGrid { get; set; } = default!;
    private readonly IService<ClientDTO> _clientService = clientService;
    public ClientDTO NewClient { get; set; } = new ClientDTO();
    public IQueryable<ClientDTO>? Clients { get; set; }
    private readonly IToastService ToastService = toastService;
    public event Action? OnDataChanged;
    public string SearchString {get; set;} = string.Empty;
    public PaginationState Pagination { get; set; } = new PaginationState() { ItemsPerPage = 10 };
    public async ValueTask<GridItemsProviderResult<ClientDTO>> GetDataAsync(GridItemsProviderRequest<ClientDTO> request)
    {
        var baseQuery = await _clientService.GetFilteredQuerableAsync(
            new QueryFilter() { Search = SearchString }  
        );

        var totalCount = await baseQuery.CountAsync();
        var clients = await baseQuery
            .Skip(request.StartIndex)
            .Take(request.Count ?? Pagination.ItemsPerPage)
            .ToListAsync();

        return GridItemsProviderResult.From<ClientDTO>(clients, totalCount);
    }

    public async Task<bool> CreateClientsAsync()
    {
        var res = await _clientService.CreateAsync(NewClient);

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

    public void HandlePersonTypeChange(ChangeEventArgs changeEventArgs)
    {
        var stringValue = changeEventArgs.Value?.ToString();

        if (string.IsNullOrWhiteSpace(stringValue) || stringValue == "-1")
        {
            NewClient.PersonType = PersonType.LegalPerson;
        }
        else
        {
            NewClient.PersonType = Enum.Parse<PersonType>(stringValue);
        }
    }
}