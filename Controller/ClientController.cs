
using LanguageExt;
using Microsoft.AspNetCore.Mvc;
using OpenSale.Components.Pages.Client.Data;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.Controller
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ClientController(IService<ClientDTO> clientService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<ClientDTO>>> GetClients([FromQuery] QueryFilter filter)
        {
            var clients = await clientService.GetAllAsync(filter);

            return clients.Match<ActionResult<List<ClientDTO>>>(
                clients => Ok(clients),
                error => error switch
                {
                    var e when e == ErrorDomain.DataBaseError => StatusCode(503, e.Description),
                    var e when e == ErrorDomain.UnknownError => StatusCode(500, e.Description),
                    _ => StatusCode(500)
                }
            );
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ClientDTO>> GetClientById(int id)
        {
            var client = await clientService.GetByIdAsync(id);
            return client.Match<ActionResult<ClientDTO>>(
                client => Ok(client),
                error => error switch
                {
                    var e when e == ErrorDomain.NotFound => NotFound(),
                    var e when e == ErrorDomain.DataBaseError => StatusCode(503, e.Description),
                    var e when e == ErrorDomain.UnknownError => StatusCode(500, e.Description),
                    _ => StatusCode(500)
                }
            );
        }
        private ActionResult<ClientDTO> DocumentAlreadyExists(ClientDTO dto, ErrorDomain e)
        {
            ModelState.AddModelError(nameof(dto.Document), "Documento já cadastrado.");
            return BadRequest(ModelState);
        }

        [HttpPost]
        public async Task<ActionResult<ClientDTO>> CreateClient(ClientDTO clientCreateDTO)
        {
            Either<ClientDTO, ErrorDomain> result = await clientService.CreateAsync(clientCreateDTO);

            return result.Match(
                client => CreatedAtAction(nameof(GetClientById), new { id = client.ShortId }, client),
                error => error switch
                {
                    var e when e == ErrorDomain.Exists => DocumentAlreadyExists(clientCreateDTO, e),
                    var e when e == ErrorDomain.DataBaseError => StatusCode(503, e.Description),
                    var e when e == ErrorDomain.UnknownError => StatusCode(500, $"Erro ao criar cliente: {e.Description}"),
                    _ => StatusCode(500)
                }
            );
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteClient (Guid id)
        {
            await clientService.DeleteAsync(new ClientDTO() { Id = id });
            return Ok();
        }

        [HttpPut]
        public async Task<ActionResult> DeleteClient (ClientDTO clientDTO)
        {
            var res = await clientService.UpdateAsync(clientDTO);
            return res.Match<ActionResult>(
                val => Ok(),
                err => BadRequest(err.Description)
            );
        }
    }
}