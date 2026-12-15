
using Microsoft.AspNetCore.Mvc;
using CMaps.Api.Dtos;
using CMaps.Data.Serveis;

namespace CMaps.Api.Controllers;

[ApiController]
[Route("api/usuaris")]
public class UsuarisController : ControllerBase
{
    private readonly UsuariService _usuaris;

    public UsuarisController(UsuariService usuaris)
    {
        _usuaris = usuaris;
    }

    [HttpGet]
    public ActionResult<List<UsuariDTO>> Llistat()
    {
        var usuaris = _usuaris.Llistat().Select(Mapejador.AUsuari).ToList();

        return Ok(usuaris);
    }
}
