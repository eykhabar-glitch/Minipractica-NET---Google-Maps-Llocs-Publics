
using CMaps.Data.Entitats;
using CMaps.Data.Excepcions;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data.Serveis;

public record Mitjanes(
    double? Neteja,
    double? Olor,
    double? Privacitat,
    double? Global
);

public class LlocService
{
    private readonly CMapsContext _ctx;

    public LlocService(CMapsContext ctx)
    {
        _ctx = ctx;
    }

    public (List<LlocPublic> Elements, int Total) Llistat(int? idZona,string? cerca,TipusLloc? tipus,int pagina,int mida)
    {
        if (pagina < 1)
            pagina = 1;

        if (mida < 1)
            mida = 20;

        if (mida > 50)
            mida = 50;

        IQueryable<LlocPublic> query = _ctx.Llocs;

        if (idZona.HasValue)
            query = query.Where(l => l.ZonaId == idZona.Value);

        if (!string.IsNullOrWhiteSpace(cerca))
            query = query.Where(l =>EF.Functions.Like(l.Nom, $"%{cerca}%"));

        if (tipus.HasValue)
            query = query.Where(l => l.Tipus == tipus.Value);

        int total = query.Count();

        List<LlocPublic> elements = query.OrderBy(l => l.Nom).Skip((pagina - 1) * mida).Take(mida).ToList();

        return (elements, total);
    }

    public LlocPublic Detall(int idLloc)
    {
        var lloc = _ctx.Llocs.FirstOrDefault(l => l.LlocID == idLloc);

        if (lloc == null)
            throw new NoTrobatException($"No existeix el lloc {idLloc}");

        return lloc;
    }

    public Mitjanes PuntuacioMitjana(int idLloc)
    {
        var query = _ctx.Ressenyes.Where(r => r.LlocId == idLloc);

        double? neteja = query.Select(r => (double?)r.Neteja).Average();

        double? olor = query.Select(r => (double?)r.Olor).Average();

        double? privacitat = query.Select(r => (double?)r.Privacitat).Average();

        double? global = null;

        if (neteja.HasValue && olor.HasValue && privacitat.HasValue)
        {
            global = (neteja.Value + olor.Value + privacitat.Value) / 3.0;
        }

        return new Mitjanes(neteja,olor,privacitat,global);
    }
}
