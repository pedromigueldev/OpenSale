using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Extensions;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.Controller;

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