
using CMaps.Data;
using Microsoft.EntityFrameworkCore;
using CMaps.Data.Entitats;
using CMaps.Data.Serveis;

using var ctx = new CMapsContext();

ctx.Database.EnsureDeleted();
ctx.Database.EnsureCreated();

var connection = ctx.Database.GetDbConnection();
connection.Open();

Console.WriteLine("_____________________________________SQLite Test________________________________________________________");


foreach (var table in new[] { "Zones", "Llocs" })
{
    using var command = connection.CreateCommand();
    command.CommandText = $"PRAGMA table_info('{table}')";

    using var reader = command.ExecuteReader();

    while (reader.Read())
    {
        string column = reader.GetString(1);
        string type = reader.GetString(2);

        if (column == "Tipus" || column == "Estat")
            Console.WriteLine($"{table}.{column}: {type}");
    }
}


using (var command = connection.CreateCommand())
{
    command.CommandText = "SELECT name, tbl_name, sql FROM sqlite_master WHERE type = 'index' AND sql IS NOT NULL; ";

    using var reader = command.ExecuteReader();

    Console.WriteLine("____________________________________");

    while (reader.Read())
    {
        Console.WriteLine($"{reader.GetString(1)}: {reader.GetString(0)}");
        Console.WriteLine(reader.GetString(2));
    }
}

connection.Close();

Console.WriteLine("_____________________________________SQLite Test Completed ________________________________________________________");









Console.WriteLine("_______________________________Google maps - lloc public___________________________________________________________ ");

ctx.Database.EnsureDeleted();
ctx.Database.EnsureCreated();

var llocService = new LlocService(ctx);
var ressenyaService = new RessenyaService(ctx);
var zonaService = new ZonaService(ctx);
var usuariService = new UsuariService(ctx);

Console.WriteLine("________________________________Zones_______________________________________________________________________________");

void MostrarZones(Zona zona, int nivell)
{

    Console.WriteLine($"{zona.Nom} ({zona.Tipus})");

    foreach (var subzona in zona.Subzones.OrderBy(z => z.Nom))
    {
        MostrarZones(subzona, nivell + 1);
    }
}

foreach (var zona in zonaService.Arrels())
{
    MostrarZones(zona, 0);
}


Console.WriteLine("__________________________________lista de llocs____________________________________________________________________");

var resultat = llocService.Llistat(null, null, null, 1, 50);

Console.WriteLine($"Total de llocs: {resultat.Total}");

foreach (var lloc in resultat.Elements)
{
    Console.WriteLine($"{lloc.LlocID} - {lloc.Nom} -- " + $"Tipus: {lloc.Tipus} -- " + $"Ressenyes: {lloc.Ressenyes.Count}");
}


Console.WriteLine("_________________________________ Detall y mitjanes___________________________________________________________________");

var llocAmbRessenyes = ctx.Llocs.ToList().First(l => l.Ressenyes.Any());

var llocSenseRessenyes = ctx.Llocs.ToList().First(l => !l.Ressenyes.Any());

void MostrarDetall(int id)
{
    var lloc = llocService.Detall(id);
    var mitjanes = llocService.PuntuacioMitjana(id);

    Console.WriteLine($"lloc: {lloc.Nom}");
    Console.WriteLine($"zona: {lloc.Zona.Nom}");
    Console.WriteLine($"creador: {lloc.Creador.NomUsuari}");
    Console.WriteLine($"nombre de ressenyes: {lloc.Ressenyes.Count}");
    Console.WriteLine($"neteja: {mitjanes.Neteja}");
    Console.WriteLine($"olor: {mitjanes.Olor}");
    Console.WriteLine($"privacitat: {mitjanes.Privacitat}");
    Console.WriteLine($"global: {mitjanes.Global}");
}

Console.WriteLine("lloc amb ressenyes:");
MostrarDetall(llocAmbRessenyes.LlocID);

Console.WriteLine("lloc sense ressenyes:");
MostrarDetall(llocSenseRessenyes.LlocID);


Console.WriteLine("______________________________________________ Proves de errors __________________________________________________");

void ProvarError(string nom, Action accio)
{
    Console.Write($"{nom}:");

    try
    {
        accio();
        Console.WriteLine("No s'ha produït cap error.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"{ex.GetType().Name} - {ex.Message}");
    }
}

Ressenya NovaRessenya(int neteja = 5)
{
    return new Ressenya
    {
        Neteja = neteja,
        Olor = 5,
        Privacitat = 5
    };
}


var ressenyaExistent = ctx.Ressenyes.First();

ProvarError("Ressenya duplicada", () =>ressenyaService.Afegir(ressenyaExistent.LlocId,ressenyaExistent.UsuariID,NovaRessenya()));


var llocPropi = ctx.Llocs.First();

ProvarError("Valorar el propi lloc", () =>ressenyaService.Afegir(llocPropi.LlocID,llocPropi.IdCreador,NovaRessenya()));


var usuariProva = ctx.Usuaris.First();

var llocPerPuntuacio = ctx.Llocs.ToList().First(l => l.Estat != Estat.TANCAT && l.IdCreador != usuariProva.UsuariID && !ctx.Ressenyes.Any(r => r.LlocId == l.LlocID && r.UsuariID == usuariProva.UsuariID));

ProvarError("Puntuació fora del rang", () => ressenyaService.Afegir( llocPerPuntuacio.LlocID, usuariProva.UsuariID, NovaRessenya(7)));


ProvarError("Lloc inexistent", () => ressenyaService.Afegir( 999999, usuariProva.UsuariID, NovaRessenya()));


var llocTancat = ctx.Llocs.First(l => l.Estat == Estat.TANCAT);

var usuariLlocTancat = ctx.Usuaris.First(u => u.UsuariID != llocTancat.IdCreador);

ProvarError("Lloc tancat", () => ressenyaService.Afegir(llocTancat.LlocID,usuariLlocTancat.UsuariID,NovaRessenya()));


Console.WriteLine("________________________________________________ Afegir ressenya___________________________________________________________");

var usuariNou = ctx.Usuaris.First();

var llocNou = ctx.Llocs.ToList().First(l =>l.Estat != Estat.TANCAT && l.IdCreador != usuariNou.UsuariID && !ctx.Ressenyes.Any(r =>r.LlocId == l.LlocID && r.UsuariID == usuariNou.UsuariID));

int karmaAbans = usuariNou.Karma;

Console.WriteLine($"Usuari: {usuariNou.NomUsuari}");
Console.WriteLine($"Karma abans: {karmaAbans}");

var nova = ressenyaService.Afegir(llocNou.LlocID,usuariNou.UsuariID,NovaRessenya());

Console.WriteLine($"Ressenya creada per al lloc: {llocNou.Nom}");
Console.WriteLine($"Karma després: {usuariNou.Karma}");


Console.WriteLine("________________________________________________ Millors ressenyas _______________________________________________________");

var millors = ressenyaService.DeLloc(llocAmbRessenyes.LlocID,"millors",1,10);

Console.WriteLine($"Total de ressenyes: {millors.Total}");

foreach (var r in millors.Elements)
{
    Console.WriteLine($"Usuari: {r.Usuari.NomUsuari} -- " + $"Neteja: {r.Neteja} -- " + $"Olor: {r.Olor} -- " + $"Privacitat: {r.Privacitat}");
}


Console.WriteLine("__________________________________________________ Resum de usuaris _______________________________________________________");

foreach (var resum in usuariService.Llistat())
{
    Console.WriteLine($"{resum.Usuari.NomUsuari} -- " +$"Ressenyes: {resum.NumRessenyes} -- " + $"Llocs creats: {resum.NumLlocsCreats}");
}

Console.WriteLine("_________________________________________________ Final ___________________________________________________________________");

Console.ReadKey();