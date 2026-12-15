
using Microsoft.AspNetCore.Mvc;
using CMaps.Api.Dtos;
using CMaps.Data.Entitats;
using CMaps.Data.Serveis;
using CMaps.Data.Excepcions;

namespace CMaps.Api.Controllers;

[ApiController]
[Route("api/llocs")]
public class LlocsController : ControllerBase
{
    private readonly LlocService _llocs;
    private readonly RessenyaService _ressenyes;
    private readonly UsuariService _usuaris;

    public LlocsController(LlocService llocs,RessenyaService ressenyes,UsuariService usuaris)
    {
        _llocs = llocs;
        _ressenyes = ressenyes;
        _usuaris = usuaris;
    }

    // GET /api/llocs
    [HttpGet]
    public ActionResult<Pagina<LlocResumDTO>> Llistat([FromQuery] int? idZona,[FromQuery] string? cerca,[FromQuery] TipusLloc? tipus,[FromQuery] int pagina = 1,[FromQuery] int mida = 20)
    {
        var resultat = _llocs.Llistat(idZona, cerca, tipus, pagina, mida);

        var elements = resultat.Elements.Select(Mapejador.ALlocResum).ToList();

        return Ok(new Pagina<LlocResumDTO>(pagina, mida, resultat.Total, elements));
    }

    // GET /api/llocs/{id}
    [HttpGet("{id}")]
    public ActionResult<LlocDetallDTO> Detall(int id)
    {
        try
        {
            var lloc = _llocs.Detall(id);
            var mitjanes = _llocs.PuntuacioMitjana(id);

            return Ok(Mapejador.ALlocDetall(lloc, mitjanes));
        }
        catch (NoTrobatException e)
        {
            return Problem(e.Message, statusCode: 404);
        }
    }

    // GET /api/llocs/{id}/ressenyes
    [HttpGet("{id}/ressenyes")]
    public ActionResult<Pagina<RessenyaDTO>> DeLloc(int id,[FromQuery] string? ordre = "recents",[FromQuery] int pagina = 1,[FromQuery] int mida = 20,[FromHeader(Name = "X-Usuari-Id")] int? idUsuari = null)
    {
        try
        {
            var resultat = _ressenyes.DeLloc(id, ordre, pagina, mida);

            var elements = resultat.Elements.Select(r => Mapejador.ARessenya(r, null)).ToList();

            return Ok(new Pagina<RessenyaDTO>(
                pagina, mida, resultat.Total, elements));
        }
        catch (NoTrobatException e)
        {
            return Problem(e.Message, statusCode: 404);
        }
    }

    // POST /api/llocs/{id}/ressenyes
    [HttpPost("{id}/ressenyes")]
    public ActionResult<RessenyaDTO> Afegir(int id,[FromBody] RessenyaCreateDTO dto,[FromHeader(Name = "X-Usuari-Id")] int? idUsuari)
    {
        if (idUsuari == null || !_usuaris.Existeix(idUsuari.Value))
        {
            return Problem("Cal la capçalera X-Usuari-Id amb un usuari existent",statusCode: 401);
        }

        try
        {
            var ressenya = _ressenyes.Afegir(id,idUsuari.Value,new Ressenya
                {
                    Neteja = dto.Neteja,
                    Olor = dto.Olor,
                    Privacitat = dto.Privacitat,
                    Comentari = dto.Comentari
                });

            return StatusCode(201,Mapejador.ARessenya(ressenya));
        }
        catch (NoTrobatException e)
        {
            return Problem(e.Message, statusCode: 404);
        }
        catch (ProhibitException e)
        {
            return Problem(e.Message, statusCode: 403);
        }
        catch (ConflicteException e)
        {
            return Problem(e.Message, statusCode: 409);
        }
        catch (DadesInvalidesException e)
        {
            return Problem(e.Message, statusCode: 400);
        }
    }
}
