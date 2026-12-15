
using Microsoft.AspNetCore.Mvc;
using CMaps.Data.Serveis;
using CMaps.Data.Entitats;

namespace CMaps.Api.Controllers;

[ApiController]
[Route("api/zones")]
public class ZonesController : ControllerBase
{
    private readonly ZonaService _zones;

    public ZonesController(ZonaService zones)
    {
        _zones = zones;
    }

    [HttpGet]
    public ActionResult<List<Zona>> Arrels()
    {
        return Ok(_zones.Arrels());
    }
}
