using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;
using OpenSale.Components.Pages.Store.Data;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.Controller
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ProductController(IService<ProductDTO> Service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<ProductApiGetDTO>>> GetAll([FromQuery] QueryFilter filter)
        {
            var clients = await Service.GetAllAsync(filter);

            return clients.Match<ActionResult<List<ProductApiGetDTO>>>(
                clients => Ok(clients.Select(e => e.ToApiDTO())),
                error => Ok(new List<ProductApiGetDTO>())
            );
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductApiGetDTO>> GetById(int id)
        {
            var domain = await Service.GetByIdAsync(id);
            return domain.Match<ActionResult<ProductApiGetDTO>>(
                dto => Ok(dto.ToApiDTO()),
                error => error switch
                {
                    var e when e == ErrorDomain.NotFound => NotFound(e),
                    var e when e == ErrorDomain.DataBaseError => StatusCode(503, e),
                    var e when e == ErrorDomain.UnknownError => StatusCode(500, e),
                    _ => StatusCode(500)
                }
            );
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ProductApiCreateDTO dto)
        {
            var result = await Service.CreateAsync(dto.ToDomainDTO());

            return result.Match<ActionResult>(
                model =>
                {
                    Request.Headers.Location = $"/api/v1/Product/{model.ShortId}";
                    return CreatedAtAction(nameof(Create), new { id = model.ShortId });
                },
                error => error switch
                {
                    var e when e == ErrorDomain.Exists => Conflict(e),
                    var e when e == ErrorDomain.DataBaseError => StatusCode(503, e),
                    var e when e == ErrorDomain.UnknownError => StatusCode(500, e),
                    var e => Conflict(e.Description)
                }
            );
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete (int id)
        {
            var res = await Service.GetByIdAsync(id);
            await res.Match(
                Service.DeleteAsync,
                e => Task.CompletedTask
            );
            
            return Ok();
        }

        // [HttpPut]
        // public async Task<ActionResult> Update (StoreApiDTO dto)
        // {
        //     var res = await Service.UpdateAsync(dto.ToDomainDTO());
        //     return res.Match<ActionResult>(
        //         val => Ok(),
        //         err => BadRequest(err.Description)
        //     );
        // }
    }
}