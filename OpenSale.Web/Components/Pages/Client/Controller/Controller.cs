
using Microsoft.AspNetCore.Mvc;
using OpenSale.Web.Components.Pages.Client.Data;
using OpenSale.Web.Components.Pages.Supplier.Data;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.Controller
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ClientsController(IService<ClientDTO> Service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<ClientsDTOApi>>> GetAll([FromQuery] QueryFilter filter)
        {
            var clients = await Service.GetAllAsync(filter);

            return clients.Match<ActionResult<List<ClientsDTOApi>>>(
                clients => Ok(clients.Select(e => e.ToApiDTO())),
                error => Ok(new List<ClientsDTOApi>())
            );
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ClientsDTOApi>> GetById(int id)
        {
            var client = await Service.GetByIdAsync(id);
            return client.Match<ActionResult<ClientsDTOApi>>(
                client => Ok(client.ToApiDTO()),
                error => error switch
                {
                    var e when e == ErrorDomain.NotFound => NotFound(),
                    var e when e == ErrorDomain.DataBaseError => StatusCode(503, e.Description),
                    var e when e == ErrorDomain.UnknownError => StatusCode(500, e.Description),
                    _ => StatusCode(500)
                }
            );
        }

        [HttpPost]
        public async Task<ActionResult<ClientsDTOApi>> Create(ClientsDTOApi clientCreateDTO)
        {
            var result = await Service.CreateAsync(clientCreateDTO.ToDomainDTO());

            return result.Match<ActionResult<ClientsDTOApi>>(
                client => CreatedAtAction(nameof(Create), new { id = client.ShortId }, client.ToApiDTO()),
                error => error switch
                {
                    var e when e == ErrorDomain.Exists => Conflict(e.Description),
                    var e when e == ErrorDomain.DataBaseError => StatusCode(503, e.Description),
                    var e when e == ErrorDomain.UnknownError => StatusCode(500, $"Erro ao criar recurso: {e.Description}"),
                    _ => StatusCode(500)
                }
            );
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete (Guid id)
        {
            await Service.DeleteAsync(new () { Id = id });
            return Ok();
        }

        [HttpPut]
        public async Task<ActionResult> Update (ClientsDTOApi dto)
        {
            var res = await Service.UpdateAsync(dto.ToDomainDTO());
            return res.Match<ActionResult>(
                val => Ok(),
                err => BadRequest(err.Description)
            );
        }
    }
}