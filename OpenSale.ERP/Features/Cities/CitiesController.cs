using Microsoft.AspNetCore.Mvc;
using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Interfaces;

namespace OpenSale.ERP.Features.Cities;

using ICitiesService = IService<City, CityDto, CityOptional, CityId>;

public class CitiesController(ICitiesService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<CityDto>>> GetAll([FromQuery] PageQuery<City> query, CancellationToken ct = default)
    {
        var res = await service.GetAllAsync(query.ToFilter(), ct);
        if (res is ErrorDomain error) return Problem(error.Message);

        var (items, total) = res.Unwrap();
        return new PagedResponse<CityDto>(items, total, query.Page, query.PageSize);
    }

    [HttpGet("{code:int}")]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<string>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CityDto>> GetById(int code, CancellationToken ct = default)
    {
        var id = CityId.Create(code);
        if (id is not CityId cityId) return BadRequest(string.Join("\n", id.UnwrapErr().Select(e => e.ErrorMessage)));

        var res = await service.GetByIdAsync(cityId, ct);
        if (res is ErrorDomain error) return NotFound(error.Message);

        return res.Unwrap();
    }

    [HttpPost]
    [ProducesResponseType<CityDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CityDto>> Create(CityDto dto, CancellationToken ct = default)
    {
        var res = await service.CreateAsync(dto, ct);
        if (res is ErrorDomain error) return BadRequest(error.Message);

        var city = res.Unwrap();
        return CreatedAtAction(nameof(GetById), new { code = city.CityCode.Key }, city);
    }

    // [HttpDelete("{code:int}")]
    // [ProducesResponseType(StatusCodes.Status204NoContent)]
    // public async Task<NoContentResult> Delete(int code, CancellationToken ct = default)
    // {
    //     await service.DeleteAsync(code, ct);
    //     return NoContent();
    // }
}
