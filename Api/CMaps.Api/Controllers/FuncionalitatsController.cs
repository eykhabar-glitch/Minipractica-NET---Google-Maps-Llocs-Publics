
using Microsoft.AspNetCore.Mvc;

namespace CMaps.Api.Controllers;

[ApiController]
[Route("api/funcionalitats")]
public class FuncionalitatsController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            zones = false,
            vots = false,
            denuncies = false,
            geo = false,
            auth = false
        });
    }
}
