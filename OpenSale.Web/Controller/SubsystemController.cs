using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Extensions;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.Controller;

[ApiController]
[Route("api/v1/[controller]")]
public class SubsystemController(IService<SubsystemDTO> service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> PostSubsystem([FromBody] SubsystemPOST subsystem)
    {
        var result = await service.CreateAsync(subsystem.ToDomain());

        return result.Match<IActionResult>(
            res =>
            {
                res.Store = null;
                return Ok(res);
            },
            NotFound
        ); 
    }
}