using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Interfaces;

namespace OpenSale.ERP.Features.Banks;

using IBanksService = IService<Bank, BankDto, BankOptional, string>;

public class BanksController(IBanksService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<BankDto>>> GetAll([FromQuery] PageQuery<Bank> query, CancellationToken ct = default)
    {
        var res = await service.GetAllAsync(query.ToFilter(), ct);
        if (res is ErrorDomain error) return Problem(error.Message);

        var (items, total) = res.Unwrap();
        return new PagedResponse<BankDto>(items, total, query.Page, query.PageSize);
    }

    [HttpGet("{code}")]
    [ProducesResponseType<string>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BankDto>> GetById(string code, CancellationToken ct = default)
    {
        var res = await service.GetByIdAsync(code, ct);
        if (res is ErrorDomain error) return NotFound(error.Message);

        return res.Unwrap();
    }

    [HttpPost]
    [ProducesResponseType<BankDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BankDto>> Create(BankDto dto, CancellationToken ct = default)
    {
        var res = await service.CreateAsync(dto, ct);
        if (res is ErrorDomain error) return BadRequest(error.Message);

        var Bank = res.Unwrap();
        return CreatedAtAction(nameof(GetById), new { code = Bank.Code }, Bank);
    }

    [HttpPost("{id}")]
    [ProducesResponseType<BankDto>(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> Delete(string id, CancellationToken ct = default)
    {
        _ = await service.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpPatch("{code}")]
    [ProducesResponseType<BankDto>(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> Update(string code, BankOptional bankOptional, CancellationToken ct = default)
    {
        var res = await service.UpdateAsync(code, bankOptional, ct);
        if (res is not BankDto some) return Problem(res.UnwrapErr().Message);
        return Ok(some);
    }
}
