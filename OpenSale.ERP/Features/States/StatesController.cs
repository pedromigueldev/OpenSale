using Microsoft.AspNetCore.Mvc;
using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Interfaces;

namespace OpenSale.ERP.Features.States;

using IStatesService = IService<State, StateDto, StateOptional, StateId>;

public class StatesController(IStatesService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<StateDto>>> GetAll([FromQuery] PageQuery<State> query, CancellationToken ct = default)
    {
        var res = await service.GetAllAsync(query.ToFilter(), ct);
        if (res is ErrorDomain error) return Problem(error.Message);

        var (items, total) = res.Unwrap();
        return new PagedResponse<StateDto>(items, total, query.Page, query.PageSize);
    }

    [HttpGet("{code:int}")]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<string>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StateDto>> GetById(int code, CancellationToken ct = default)
    {
        var id = StateId.Create(code);
        if (id is not StateId stateId) return BadRequest(string.Join("\n", id.UnwrapErr().Select(e => e.ErrorMessage)));

        var res = await service.GetByIdAsync(stateId, ct);
        if (res is ErrorDomain error) return NotFound(error.Message);
        return res.Unwrap();
    }
}
