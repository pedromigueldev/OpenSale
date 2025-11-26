using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Components.Pages.Client.Create;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class ClientViewModel(IService<ClientDTO> clientService, IToastService toastService, IDialogService DialogService, NavigationManager navigation) : IClientViewModel
{
    private readonly IDialogService DialogService = DialogService;
    private readonly IService<ClientDTO> _clientService = clientService;
    private readonly IToastService _toastService = toastService;
    private readonly NavigationManager _navigation = navigation;
    private string _searchString = string.Empty;
    private PersonType? _documentFilter = null;
    public event PropertyChangedEventHandler? PropertyChanged;
    public PersonType? DocumentFilter
    {
        get => _documentFilter;
        set
        {
            _documentFilter = value;
            OnPropertyChanged(nameof(DocumentFilter));
        }
    }

    public string SearchString
    {
        get => _searchString;
        set
        {
            _searchString = value;
            OnPropertyChanged(nameof(SearchString));
        }
    }

    public FluentDataGrid<ClientDTO> DataGrid { get; set; } = default!;
    public ClientDTO NewClient { get; set; } = new ClientDTO();
    public IQueryable<ClientDTO>? Clients { get; set; }
    public PaginationState Pagination { get; set; } = new PaginationState() { ItemsPerPage = 10 };

    public async ValueTask<GridItemsProviderResult<ClientDTO>> GetDataAsync(GridItemsProviderRequest<ClientDTO> request)
    {
        var baseQuery = await _clientService.GetFilteredQuerableAsync(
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
        var res = await _clientService.CreateAsync(NewClient);

        if (res is not null)
        {
            _toastService.ShowToast(
                ToastIntent.Success,
                "Cliente criado.",
                5000
            );
            _navigation.NavigateTo("/client");
        }
        else
        {
            DialogParameters parameters = new()
            {
                Title = $"Erro ao salvar.",
                TitleTypo = Typography.H2,
                PrimaryAction = "Entendi",
                PrimaryActionEnabled = true,
                SecondaryAction = null,
                SecondaryActionEnabled = false,
                Width = "500px",
                TrapFocus = true,
                Modal = true,
                PreventScroll = true
            };

            IDialogReference dialog = await DialogService.ShowDialogAsync<DocumentExistsDialog>(parameters);
        }

        return res is not null;
    }

    public async Task<bool> DeleteClientAsync(ClientDTO dto)
    {
        return await _clientService.DeleteAsync(dto.ShortId);
    }

    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null!)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}