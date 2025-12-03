
using LanguageExt;
using Microsoft.AspNetCore.Mvc;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.Controller
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ClientController(ILogger<ClientController> logger, IService<ClientDTO> clientService) : ControllerBase
    {
        private readonly ILogger<ClientController> _logger = logger;
        private readonly IService<ClientDTO> _clientService = clientService;

        [HttpGet]
        public async Task<ActionResult<List<ClientDTO>>> GetClients([FromQuery] QueryFilter filter)
        {
            var clients = await _clientService.GetAllAsync(filter);

            return clients.Match<ActionResult<List<ClientDTO>>>(
                clients => Ok(clients),
                error => error switch
                {
                    var e when e == Error.DataBaseError => StatusCode(503, e.Description),
                    var e when e == Error.UnknownError => StatusCode(500, e.Description),
                    _ => StatusCode(500)
                }
            );
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ClientDTO>> GetClientById(int id)
        {
            var client = await _clientService.GetByIdAsync(id);
            return client.Match<ActionResult<ClientDTO>>(
                client => Ok(client),
                error => error switch
                {
                    var e when e == ClientError.NotFound => NotFound(),
                    var e when e == Error.DataBaseError => StatusCode(503, e.Description),
                    var e when e == Error.UnknownError => StatusCode(500, e.Description),
                    _ => StatusCode(500)
                }
            );
        }
        private ActionResult<ClientDTO> DocumentAlreadyExists(ClientDTO dto, Error e)
        {
            ModelState.AddModelError(nameof(dto.Document), "Documento já cadastrado.");
            return BadRequest(ModelState);
        }

        [HttpPost]
        public async Task<ActionResult<ClientDTO>> CreateClient(ClientDTO clientCreateDTO)
        {
            Either<ClientDTO, Error> result = await _clientService.CreateAsync(clientCreateDTO);

            return result.Match<ActionResult<ClientDTO>>(
                client => CreatedAtAction(nameof(GetClientById), new { id = client.ShortId }, client),
                error => error switch
                {
                    var e when e == ClientError.DocumentExists => DocumentAlreadyExists(clientCreateDTO, e),
                    var e when e == Error.DataBaseError => StatusCode(503, e.Description),
                    var e when e == Error.UnknownError => StatusCode(500, $"Erro ao criar cliente: {e.Description}"),
                    _ => StatusCode(500)
                }
            );
        }
    }
}