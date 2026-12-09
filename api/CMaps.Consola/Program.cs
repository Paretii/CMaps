using CMaps.Data;
using CMaps.Data.Entitats;
using CMaps.Data.Excepcions;
using CMaps.Data.Serveis;
using Microsoft.EntityFrameworkCore;

using var ctx = new CMapsContext();
ctx.Database.EnsureDeleted();   // cada execució parteix del seed
ctx.Database.EnsureCreated();   // taules + seed

// Només variant A: índex espacial
ctx.Database.ExecuteSqlRaw("CREATE SPATIAL INDEX IX_Llocs_Ubicacio ON Llocs(Ubicacio)");

var llocs = new LlocService(ctx);
var ressenyes = new RessenyaService(ctx);
var zones = new ZonaService(ctx);
var usuaris = new UsuariService(ctx);

// Per escriure "null" quan no hi ha mitjana
string N(double? d) => d?.ToString("0.00") ?? "null";

void Titol(string t) => Console.WriteLine($"\n===== {t} =====");

// 1. ARBRE DE ZONES (recursiu)
Titol("Arbre de zones");

void EscriureZona(Zona z, int nivell)
{
    Console.WriteLine(new string(' ', nivell * 2) + $"{z.Nom} ({z.Tipus})");
    foreach (var sub in z.Subzones)          // lazy loading
        EscriureZona(sub, nivell + 1);
}

foreach (var arrel in zones.Arrels())
    EscriureZona(arrel, 0);

// 2. LLISTAT DE LLOCS AMB CERCA
Titol("Llistat de llocs amb cerca \"Lavabo\"");

var (elements, total) = llocs.Llistat(null, "Lavabo", null, 1, 20);
Console.WriteLine($"Total: {total}");
foreach (var l in elements)
    Console.WriteLine($"- {l.Nom} ({l.Ressenyes.Count} ressenyes)");

// 3. DETALL I MITJANES (amb i sense ressenyes)
Titol("Detall i mitjanes");

foreach (int id in new[] { 1, 8 })   // 1 té ressenyes, 8 no en té
{
    var d = llocs.Detall(id);
    var m = llocs.PuntuacioMitjana(id);
    Console.WriteLine($"{d.Nom} | Zona: {d.Zona.Nom} | Creador: {d.Creador.NomUsuari} | Estat: {d.Estat}");
    Console.WriteLine($"   Neteja {N(m.Neteja)} · Olor {N(m.Olor)} · Privacitat {N(m.Privacitat)} · Global {N(m.Global)}");
}

// 4. RESSENYA NOVA CORRECTA (karma +2)
Titol("Ressenya nova correcta");

var autor = ctx.Usuaris.First(u => u.UsuariID == 2);
int karmaAbans = autor.Karma;

var nova = ressenyes.Afegir(4, 2, new Ressenya
    { Neteja = 4, Olor = 5, Privacitat = 3, Comentari = "Molt agradable per passejar." });

Console.WriteLine($"Ressenya {nova.IdRessenya} de {nova.Usuari.NomUsuari} al lloc {nova.LlocId}");
Console.WriteLine($"Karma de {autor.NomUsuari}: {karmaAbans} → {autor.Karma}");

// 5. ERRORS D'AFEGIR
Titol("Errors d'Afegir");

void Prova(string que, Action accio)
{
    try { accio(); Console.WriteLine($"{que}: no ha fallat!"); }
    catch (CMapsException e)
    { Console.WriteLine($"{que}: {e.GetType().Name} - {e.Message}"); }
}

Prova("Duplicada", () => ressenyes.Afegir(10, 3, new Ressenya
    { Neteja = 4, Olor = 4, Privacitat = 4 }));        // l'usuari 3 ja ressenyat el 10

Prova("Lloc propi", () => ressenyes.Afegir(1, 1, new Ressenya
    { Neteja = 4, Olor = 4, Privacitat = 4 }));        // el lloc 1 el va crear l'usuari 1

Prova("Criteri fora de rang", () => ressenyes.Afegir(6, 3, new Ressenya
    { Neteja = 7, Olor = 4, Privacitat = 4 }));        // Neteja = 7

Prova("Lloc inexistent", () => ressenyes.Afegir(99, 1, new Ressenya
    { Neteja = 4, Olor = 4, Privacitat = 4 }));        // no hi ha lloc 99

Prova("Lloc tancat", () => ressenyes.Afegir(9, 1, new Ressenya
    { Neteja = 4, Olor = 4, Privacitat = 4 }));        // el lloc 9 està TANCAT

// 6. RESSENYES PER MILLORS I USUARIS
Titol("Ressenyes del lloc 1 (millors)");

var (rs, totalRs) = ressenyes.DeLloc(1, "millors", 1, 20);
Console.WriteLine($"Total: {totalRs}");
foreach (var r in rs)
{
    int suma = r.Neteja + r.Olor + r.Privacitat;
    Console.WriteLine($"- {r.Usuari.NomUsuari}: {r.Neteja}/{r.Olor}/{r.Privacitat} (suma {suma}) {r.Comentari}");
}

Titol("Usuaris");

foreach (var u in usuaris.Llistat())
    Console.WriteLine($"- {u.Usuari.NomUsuari} | karma {u.Usuari.Karma} | {u.NumRessenyes} ressenyes | {u.NumLlocsCreats} llocs creats");