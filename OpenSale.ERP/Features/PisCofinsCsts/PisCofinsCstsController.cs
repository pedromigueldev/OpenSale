using Microsoft.AspNetCore.Mvc;
using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Interfaces;

namespace OpenSale.ERP.Features.PisCofinsCsts;

using IPisCofinsCstService = IService<PisCofinsCst, PisCofinsCstDto, PisCofinsCstOptional, string>;

public class PisCofinsCstsController(IPisCofinsCstService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<PisCofinsCstDto>>> GetAll([FromQuery] PageQuery<PisCofinsCst> query, CancellationToken ct = default)
    {
        var res = await service.GetAllAsync(query.ToFilter(), ct);
        if (res is ErrorDomain error) return Problem(error.Message);

        var (items, total) = res.Unwrap();
        return new PagedResponse<PisCofinsCstDto>(items, total, query.Page, query.PageSize);
    }

    [HttpGet("{code}")]
    [ProducesResponseType<string>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PisCofinsCstDto>> GetById(string code, CancellationToken ct = default)
    {
        var res = await service.GetByIdAsync(code, ct);
        if (res is ErrorDomain error) return NotFound(error.Message);

        return res.Unwrap();
    }
}
