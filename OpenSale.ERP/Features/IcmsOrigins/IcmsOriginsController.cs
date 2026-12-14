using Microsoft.AspNetCore.Mvc;
using OpenSale.Domain.Dto;
using OpenSale.ERP.Interfaces;

namespace OpenSale.ERP.Features.IcmsOrigins;

using IIcmsOriginsService = IService<Domain.Model.IcmsOrigin, IcmsOriginDto, Domain.Model.IcmsOriginOptional, string>;

public class IcmsOriginsController(IIcmsOriginsService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<IcmsOriginDto>>> GetAll([FromQuery] PageQuery<Domain.Model.IcmsOrigin> query, CancellationToken ct = default)
    {
        var res = await service.GetAllAsync(query.ToFilter(), ct);
        if (res is ErrorDomain error) return Problem(error.Message);

        var (items, total) = res.Unwrap();
        return new PagedResponse<IcmsOriginDto>(items, total, query.Page, query.PageSize);
    }

    [HttpGet("{code}")]
    [ProducesResponseType<string>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IcmsOriginDto>> GetById(string code, CancellationToken ct = default)
    {
        var res = await service.GetByIdAsync(code, ct);
        if (res is ErrorDomain error) return NotFound(error.Message);

        return res.Unwrap();
    }
}
