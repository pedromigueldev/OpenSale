using Microsoft.AspNetCore.Mvc;
using OpenSale.DTO;

namespace OpenSale.Controller;

[ApiController]
[Route("api/v1/[controller]")]
public class SaleUploadController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult> SaleUpload([FromBody] SaleUploadDTO saleUploadDTO)
    {
        if (!ModelState.IsValid)
            return StatusCode(422, ModelState);
        return Ok();
    }
}