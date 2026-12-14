using Microsoft.AspNetCore.Mvc;
using OpenSale.Domain.Dto;
using OpenSale.ERP.Interfaces;

namespace OpenSale.ERP.Features.TableB;

using ITableBService = IService<Domain.Model.TableB, TableBDto, Domain.Model.TableBOptional, string>;

public class TableBController(ITableBService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<TableBDto>>> GetAll([FromQuery] PageQuery<Domain.Model.TableB> query, CancellationToken ct = default)
    {
        var res = await service.GetAllAsync(query.ToFilter(), ct);
        if (res is ErrorDomain error) return Problem(error.Message);

        var (items, total) = res.Unwrap();
        return new PagedResponse<TableBDto>(items, total, query.Page, query.PageSize);
    }

    [HttpGet("{code}")]
    [ProducesResponseType<string>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TableBDto>> GetById(string code, CancellationToken ct = default)
    {
        var res = await service.GetByIdAsync(code, ct);
        if (res is ErrorDomain error) return NotFound(error.Message);

        return res.Unwrap();
    }
}
