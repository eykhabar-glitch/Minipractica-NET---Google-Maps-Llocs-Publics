using CMaps.Data.Entitats;
using CMaps.Data.Excepcions;

namespace CMaps.Data.Serveis;

public class RessenyaService
{
    private readonly CMapsContext _ctx;

    public RessenyaService(CMapsContext ctx)
    {
        _ctx = ctx;
    }

    public Ressenya Afegir(int idLloc, int idUsuari, Ressenya r)
    {
        var lloc = _ctx.Llocs.FirstOrDefault(l => l.LlocID == idLloc);

        if (lloc == null)
            throw new NoTrobatException($"No existeix el lloc {idLloc}");

        var usuari = _ctx.Usuaris.FirstOrDefault(u => u.UsuariID == idUsuari);

        if (usuari == null)
            throw new NoTrobatException($"No existeix l'usuari {idUsuari}");

        if (lloc.Estat == Estat.TANCAT)
            throw new ConflicteException("No es pot ressenyar un lloc tancat.");

        if (lloc.IdCreador == idUsuari)
            throw new ProhibitException("No pots ressenyar el teu propi lloc.");

        bool existeix = _ctx.Ressenyes.Any(r => r.LlocId == idLloc && r.UsuariID == idUsuari);

        if (existeix)
            throw new ConflicteException("Ja has ressenyat aquest lloc.");

        if (r.Neteja < 1 || r.Neteja > 5 || r.Olor < 1 || r.Olor > 5 || r.Privacitat < 1 || r.Privacitat > 5)
        {
            throw new DadesInvalidesException("Les puntuacions han d'estar entre 1 i 5.");
        }

        r.LlocId = idLloc;
        r.UsuariID = idUsuari;
        r.Data = DateTime.UtcNow;

        r.Lloc = lloc;
        r.Usuari = usuari;

        usuari.Karma += 2;

        _ctx.Ressenyes.Add(r);

        _ctx.SaveChanges();

        return r;
    }

    public (List<Ressenya> Elements, int Total) DeLloc(int idLloc,string? ordre,int pagina,int mida)
    {
        bool llocExisteix = _ctx.Llocs.Any(l => l.LlocID == idLloc);

        if (!llocExisteix)
            throw new NoTrobatException($"No existeix el lloc {idLloc}");

        if (pagina < 1)
            pagina = 1;

        if (mida < 1)
            mida = 20;

        if (mida > 50)
            mida = 50;

        var query = _ctx.Ressenyes.Where(r => r.LlocId == idLloc);

        int total = query.Count();

        if (ordre?.ToLower() == "millors")
        {
            query = query.OrderByDescending(r =>r.Neteja + r.Olor + r.Privacitat).ThenByDescending(r => r.Data);
        }
        else if (ordre?.ToLower() == "pitjors")
        {
            query = query.OrderBy(r =>r.Neteja + r.Olor + r.Privacitat).ThenByDescending(r => r.Data);
        }
        else
        {
            query = query.OrderByDescending(r => r.Data);
        }

        List<Ressenya> elements = query.Skip((pagina - 1) * mida).Take(mida).ToList();

        return (elements, total);
    }
}