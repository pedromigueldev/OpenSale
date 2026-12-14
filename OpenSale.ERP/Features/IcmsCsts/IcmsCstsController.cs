using Microsoft.AspNetCore.Mvc;
using OpenSale.Domain.Dto;
using OpenSale.ERP.Interfaces;

namespace OpenSale.ERP.Features.IcmsCsts;

using IIcmsCstsService = IService<Domain.Model.IcmsCst, IcmsCstDto, Domain.Model.IcmsCstOptional, string>;

public class IcmsCstsController(IIcmsCstsService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<IcmsCstDto>>> GetAll([FromQuery] PageQuery<Domain.Model.IcmsCst> query, CancellationToken ct = default)
    {
        var res = await service.GetAllAsync(query.ToFilter(), ct);
        if (res is ErrorDomain error) return Problem(error.Message);

        var (items, total) = res.Unwrap();
        return new PagedResponse<IcmsCstDto>(items, total, query.Page, query.PageSize);
    }

    [HttpGet("{code}")]
    [ProducesResponseType<string>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IcmsCstDto>> GetById(string code, CancellationToken ct = default)
    {
        var res = await service.GetByIdAsync(code, ct);
        if (res is ErrorDomain error) return NotFound(error.Message);

        return res.Unwrap();
    }
}
