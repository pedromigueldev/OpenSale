using Microsoft.AspNetCore.Mvc;
using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Interfaces;

namespace OpenSale.ERP.Features.Cfops;

using ICfopService = IService<Cfop, CfopDto, CfopOptional, string>;

public class CfopsController(ICfopService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<CfopDto>>> GetAll([FromQuery] PageQuery<Cfop> query, CancellationToken ct = default)
    {
        var res = await service.GetAllAsync(query.ToFilter(), ct);
        if (res is ErrorDomain error) return Problem(error.Message);

        var (items, total) = res.Unwrap();
        return new PagedResponse<CfopDto>(items, total, query.Page, query.PageSize);
    }

    [HttpGet("{code}")]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<string>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CfopDto>> GetById(string code, CancellationToken ct = default)
    {
        var res = await service.GetByIdAsync(code, ct);
        if (res is ErrorDomain error) return NotFound(error.Message);
        return res.Unwrap();
    }
}
