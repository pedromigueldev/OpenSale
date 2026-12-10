using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.Extensions;

[ApiController]
public abstract class AuthenticatedSubsystemControllerBase : ControllerBase
{
    protected Subsystem GetAuthenticatedSubsystem()
    {
        if (HttpContext.Items.TryGetValue("Subsystem", out var subsystem) && 
            subsystem is Subsystem authenticatedSubsystem)
        {
            return authenticatedSubsystem;
        }
        
        throw new UnauthorizedAccessException("No authenticated subsystem found.");
    }

    protected int GetAuthenticatedSubsystemId()
    {
        if (HttpContext.Items.TryGetValue("SubsystemId", out var id) && 
            id is int subsystemId)
        {
            return subsystemId;
        }
        
        throw new UnauthorizedAccessException("No authenticated subsystem found.");
    }

    protected int GetAuthenticatedStoreId()
    {
        if (HttpContext.Items.TryGetValue("StoreId", out var id) && 
            id is int storeId)
        {
            return storeId;
        }
        
        throw new UnauthorizedAccessException("No authenticated store found.");
    }
}


[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class SubsystemAuthorizeAttribute : Attribute, IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var authService = context.HttpContext.RequestServices
            .GetRequiredService<ISubsystemAuthService>();

        var result = await authService.AuthenticateFromHeadersAsync(context.HttpContext.Request);

        result.Match(
            res =>
            {
                context.HttpContext.Items["Subsystem"] = res;
                context.HttpContext.Items["SubsystemId"] = res.Id;
                context.HttpContext.Items["StoreShortId"] = res.StoreShortId;        
            },
            err =>
            {
                context.Result = new UnauthorizedObjectResult(new
                {
                    Error = err.Code,
                    Message = err.Description,
                    Status = 401
                });      
            }
        );
    }
}