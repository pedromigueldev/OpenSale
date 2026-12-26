using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Interfaces;

namespace OpenSale.ERP.Features.Products;

using IProductsService = IService<Product, ProductDto, ProductOptional, int>;

public class ProductsController(IProductsService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<ProductDto>>> GetAll([FromQuery] PageQuery<Product> query, CancellationToken ct = default)
    {
        var res = await service.GetAllAsync(query.ToFilter(), ct);
        if (res is ErrorDomain error) return Problem(error.Message);

        var (items, total) = res.Unwrap();
        return new PagedResponse<ProductDto>(items, total, query.Page, query.PageSize);
    }

    [HttpGet("{code}")]
    [ProducesResponseType<string>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDto>> GetById(int code, CancellationToken ct = default)
    {
        var res = await service.GetByIdAsync(code, ct);
        if (res is ErrorDomain error) return NotFound(error.Message);

        return res.Unwrap();
    }

    [HttpPost("{id}")]
    [ProducesResponseType<ProductDto>(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> Delete(int id, CancellationToken ct = default)
    {
        _ = await service.DeleteAsync(id, ct);
        return NoContent();
    }
}
