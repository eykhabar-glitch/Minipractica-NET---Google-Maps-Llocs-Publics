
using CMaps.Data.Entitats;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data.Serveis;

public record UsuariResum(
    Usuari Usuari,
    int NumRessenyes,
    int NumLlocsCreats
);

public class UsuariService
{
    private readonly CMapsContext _ctx;

    public UsuariService(CMapsContext ctx)
    {
        _ctx = ctx;
    }

    public List<UsuariResum> Llistat()
    {
        return _ctx.Usuaris.Select(u => new UsuariResum(u,_ctx.Ressenyes.Count(r =>r.UsuariID == u.UsuariID),_ctx.Llocs.Count(l =>l.IdCreador == u.UsuariID))).ToList();
    }

    public bool Existeix(int idUsuari)
    {
        return _ctx.Usuaris.Any(u => u.UsuariID == idUsuari);
    }
}
