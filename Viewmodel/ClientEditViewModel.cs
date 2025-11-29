using System.ComponentModel;
using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class ClientEditViewModel(IService<ClientDTO> clientService) : IClientEditViewModel
{
    private readonly IService<ClientDTO> _clientService = clientService;
    public event PropertyChangedEventHandler? PropertyChanged;

    private ClientDTO _newClient = new();
    public ClientDTO NewClient
    {
        get => _newClient;
        set
        {
            _newClient = value;
            OnPropertyChanged(nameof(NewClient));
        }
    }

    public async Task<Either<bool, Error>> EditClientAsync(int id) => 
        NewClient.ShortId != id 
        ? ClientError.NotFound 
        : (await _clientService.UpdateAsync(NewClient.Id, NewClient)).BiMap(cli => true, error => error);

    public async Task<Either<ClientDTO, Error>> LoadClientAsync(int id) => (await _clientService.GetByIdAsync(id)).BiMap(client => NewClient = client, error => error);

    protected virtual void OnPropertyChanged(string? propertyName = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
