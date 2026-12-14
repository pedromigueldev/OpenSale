using Microsoft.AspNetCore.Mvc;
using OpenSale.Domain.Dto;
using OpenSale.ERP.Interfaces;

namespace OpenSale.ERP.Features.TableA;

using ITableAService = IService<Domain.Model.TableA, TableADto, Domain.Model.TableAOptional, string>;

public class TableAController(ITableAService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<TableADto>>> GetAll([FromQuery] PageQuery<Domain.Model.TableA> query, CancellationToken ct = default)
    {
        var res = await service.GetAllAsync(query.ToFilter(), ct);
        if (res is ErrorDomain error) return Problem(error.Message);

        var (items, total) = res.Unwrap();
        return new PagedResponse<TableADto>(items, total, query.Page, query.PageSize);
    }

    [HttpGet("{code}")]
    [ProducesResponseType<string>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TableADto>> GetById(string code, CancellationToken ct = default)
    {
        var res = await service.GetByIdAsync(code, ct);
        if (res is ErrorDomain error) return NotFound(error.Message);

        return res.Unwrap();
    }
}
