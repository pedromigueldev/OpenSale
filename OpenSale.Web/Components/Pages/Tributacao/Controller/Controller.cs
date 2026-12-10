using Microsoft.AspNetCore.Mvc;
using OpenSale.Web.Components.Pages.Store.Data;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.Controller
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class TributacaoController(IService<TributacaoDTO> Service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<TributacaoApiDTO>>> GetAll([FromQuery] QueryFilter filter)
        {
            var clients = await Service.GetAllAsync(filter);

            return clients.Match<ActionResult<List<TributacaoApiDTO>>>(
                clients => Ok(clients.Select(e => e.ToApiDTO())),
                error => Ok(new List<TributacaoApiDTO>())
            );
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TributacaoApiDTO>> GetById(int id)
        {
            var domain = await Service.GetByIdAsync(id);
            return domain.Match<ActionResult<TributacaoApiDTO>>(
                dto => Ok(dto.ToApiDTO()),
                error => error switch
                {
                    var e when e == ErrorDomain.DataBaseError => StatusCode(503, e.Code),
                    var e when e == ErrorDomain.UnknownError => StatusCode(500, e.Code),
                    _ => StatusCode(500)
                }
            );
        }

        [HttpPost]
        public async Task<ActionResult<TributacaoApiDTO>> Create(TributacaoApiDTO dto)
        {
            var result = await Service.CreateAsync(dto.ToDomainDTO());

            return result.Match<ActionResult<TributacaoApiDTO>>(
                client => CreatedAtAction(nameof(Create), new { id = client.ShortId }, client.ToApiDTO()),
                error => error switch
                {
                    var e when e == ErrorDomain.Exists => Conflict(e.Code),
                    var e when e == ErrorDomain.DataBaseError => StatusCode(503, e.Code),
                    var e when e == ErrorDomain.UnknownError => StatusCode(500, $"Erro ao criar recurso: {e.Code}"),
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
        public async Task<ActionResult> Update (TributacaoApiDTO dto)
        {
            var res = await Service.UpdateAsync(dto.ToDomainDTO());
            return res.Match<ActionResult>(
                val => Ok(),
                err => BadRequest(err.Description)
            );
        }
    }
}