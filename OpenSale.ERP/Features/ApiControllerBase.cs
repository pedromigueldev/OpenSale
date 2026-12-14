using System.Reflection.Metadata;
using Microsoft.AspNetCore.Mvc;

namespace OpenSale.ERP.Features;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
[SkipStatusCodePages]
public abstract class ApiControllerBase : ControllerBase;