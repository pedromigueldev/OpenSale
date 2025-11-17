
using Microsoft.AspNetCore.Mvc;
using OpenSale.DTO;
using OpenSale.Services;

namespace OpenSale.Controller
{
    [ApiController]
    [Route("v1/[controller]")]
    public class ClienteController(ILogger<ClienteController> logger, IService<ClientDTO> clientService) : ControllerBase
    {
        private readonly ILogger<ClienteController> _logger = logger;
        private readonly IService<ClientDTO> _clientService = clientService;

        [HttpGet]
        public async Task<ActionResult<List<ClientDTO>>> GetClients()
        {
            var clients = await _clientService.GetAllAsync();
            return Ok(clients);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ClientDTO>> GetClientById(int id)
        {
            var client = await _clientService.GetByIdAsync(id);
            if (client is null)
                 return NotFound(new ProblemDetails
                        {
                            Title = "Cliente não encontrado",
                            Detail = $"Cliente {id} não existe."
                        });

            return Ok(client);
        }

        [HttpPost]
        public async Task<ActionResult<ClientDTO>> CreateClient([FromBody] ClientDTO clientCreateDTO)
        {
            var result = await _clientService.CreateAsync(clientCreateDTO);

            if (result is null)
                return StatusCode(500, "Erro ao criar cliente.");

            return CreatedAtAction(nameof(GetClientById), new { id = result.ShortId }, result);
        }
    }
}