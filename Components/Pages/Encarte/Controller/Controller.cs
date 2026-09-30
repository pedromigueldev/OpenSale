using Microsoft.AspNetCore.Mvc;
using OpenSale.Components.Pages.Supplier.Data;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.Controller
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class EncartesController(IService<EncarteDTO
      > Service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<EncarteApiDTO>>> GetAll([FromQuery] QueryFilter filter)
        {
            var clients = await Service.GetAllAsync(filter);

            return clients.Match<ActionResult<List<EncarteApiDTO>>>(
                clients => Ok(clients.Select(e => e.ToApiDTO())),
                error => Ok(new List<EncarteApiDTO>())
            );
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EncarteApiDTO>> GetById(int id)
        {
            var domain = await Service.GetByIdAsync(id);
            return domain.Match<ActionResult<EncarteApiDTO>>(
                dto => Ok(dto.ToApiDTO()),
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
        public async Task<ActionResult<EncarteDTO>> Create(EncarteApiDTO dto)
        {
            var result = await Service.CreateAsync(dto.ToDomainDTO());

            return result.Match<ActionResult<EncarteDTO>>(
                client => CreatedAtAction(nameof(Create), new { id = client.ShortId }, client),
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
        public async Task<ActionResult> Update (EncarteApiDTO dto)
        {
            var res = await Service.UpdateAsync(dto.ToDomainDTO());
            return res.Match<ActionResult>(
                val => Ok(),
                err => BadRequest(err.Description)
            );
        }
    }
}