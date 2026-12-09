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
        
        LlocPublic? lloc = _ctx.Llocs.FirstOrDefault(l => l.LlocID == idLloc); // aqui busco en la abse de datos el sitio
        Usuari? usuari = _ctx.Usuaris.FirstOrDefault(l => l.UsuariID == idUsuari);
        if (lloc == null)
        {
            throw new NoTrobatException($"No existeix el lloc {idLloc}");
        }
        if (usuari == null)
        {
            throw new NoTrobatException($"No existeix l'usuari  {idUsuari}");
        }
        if (lloc.Estat == Enums.Estat.TANCAT)
        {
            throw new ConflicteException($"Aquest lloc {idLloc} esta tancat");
        }
        if (lloc.IdCreador == idUsuari)
        {
            throw new ProhibitException("No pots ressenyar un lloc que has creat tu");
        }
        bool jaTeRessenya = _ctx.Ressenyes.Any(x => x.LlocId == idLloc && x.UsuariID == idUsuari);
        if (jaTeRessenya)
        {
            throw new ConflicteException($"Aquest lloc {idLloc} ja te ressenya");
        }
        if (r.Olor < 1 || r.Olor > 5)
        {
            throw new DadesInvalidesException($"Numero incorrecte de l'olor ha de ser entre 1 i 5");
        }
        if (r.Neteja < 1 || r.Neteja > 5)
        {
            throw new DadesInvalidesException($"Numero incorrecte de la neteja ha de ser entre 1 i 5");
        }
        if (r.Privacitat < 1 || r.Privacitat > 5)
        {
            throw new DadesInvalidesException($"Numero incorrecte de la privacitat ha de ser entre 1 i 5");
        }
        r.LlocId = idLloc;
        r.UsuariID = idUsuari;
        r.Data = DateTime.UtcNow;
        r.Usuari = usuari;
        _ctx.Ressenyes.Add(r);
        usuari.Karma += 2;
        _ctx.SaveChanges();
        return r;
    }

    public (List<Ressenya> Elements, int Total) DeLloc(int idLloc, string? ordre, int pagina, int mida)
    {
        LlocPublic? lloc = _ctx.Llocs.FirstOrDefault(l => l.LlocID == idLloc); // aqui busco en la abse de datos el sitio
        if (lloc == null)
        {
            throw new NoTrobatException($"No existeix el lloc {idLloc}");
        }
        if (mida > 50)
        {
            mida = 50;
        }
        if (mida < 1)
        {
            mida = 20;
        }
        if (pagina < 1)
        {
            pagina = 1;
        }
        IQueryable<Ressenya> q = _ctx.Ressenyes.Where(x => x.LlocId == idLloc);
        int total = q.Count();
        switch (ordre)
        {
            case "millors": 
                q = q.OrderByDescending(x => x.Neteja + x.Olor + x.Privacitat);
                break;
            case "pitjors":
                q = q.OrderBy(x => x.Neteja + x.Olor + x.Privacitat);
                break;
            default:
                q = q.OrderBy(x => x.Data);
                break;
        }
        List<Ressenya> elements = q
            .Skip((pagina - 1) * mida)          // salta les pàgines anteriors
            .Take(mida)                         // agafa només una pàgina
            .ToList();                          // executa la consulta
        return (elements, total);
    }
}