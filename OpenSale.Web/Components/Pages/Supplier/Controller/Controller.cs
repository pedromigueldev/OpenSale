
using Microsoft.AspNetCore.Mvc;
using OpenSale.Web.Components.Pages.Supplier.Data;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.Controller
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class SuppliersController(IService<SupplierDTO> Service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<SupplierDTOApi>>> GetAll([FromQuery] QueryFilter filter)
        {
            var clients = await Service.GetAllAsync(filter);

            return clients.Match<ActionResult<List<SupplierDTOApi>>>(
                clients => Ok(clients.Select(e => e.ToApiDTO())),
                error => Ok(new List<SupplierDTOApi>())
            );
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SupplierDTOApi>> GetById(int id)
        {
            var client = await Service.GetByIdAsync(id);
            return client.Match<ActionResult<SupplierDTOApi>>(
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
        public async Task<ActionResult<SupplierDTOApi>> Create(SupplierDTOApi clientCreateDTO)
        {
            var result = await Service.CreateAsync(clientCreateDTO.ToDomainDTO());

            return result.Match<ActionResult<SupplierDTOApi>>(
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
            await Service.DeleteAsync(new SupplierDTO() { Id = id });
            return Ok();
        }

        [HttpPut]
        public async Task<ActionResult> Update (SupplierDTOApi dto)
        {
            var res = await Service.UpdateAsync(dto.ToDomainDTO());
            return res.Match<ActionResult>(
                val => Ok(),
                err => BadRequest(err.Description)
            );
        }
    }
}