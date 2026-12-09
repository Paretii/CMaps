using CMaps.Data.Entitats;
using CMaps.Data.Excepcions;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data.Serveis;

public record Mitjanes(double? Neteja, double? Olor, double? Privacitat, double? Global);

public class LlocService
{
    private readonly CMapsContext _ctx;

    public LlocService(CMapsContext ctx)
    {
        _ctx = ctx;
    }
    
    public (List<LlocPublic> Elements, int Total) Llistat(
        int? idZona, string? cerca, Enums.TipusLloc? tipus, int pagina, int mida)
    {
        if (mida > 50)
        {
            mida = 50;
        }
        if(mida < 1)
        {
            mida = 20;
        }
        if (pagina < 1)
        {
            pagina = 1;
        }
        
        IQueryable<LlocPublic> q = _ctx.Llocs;
        
        if (idZona != null)
        {
            q = q.Where(l => l.ZonaId == idZona);
        }
        if (!string.IsNullOrEmpty(cerca))
        {
            q = q.Where(l => EF.Functions.Like(l.Nom, $"%{cerca}%"));
        }
        if (tipus != null)
        {
            q = q.Where(l => l.Tipus == tipus);
        }
        int total = q.Count();
        
        List<LlocPublic> elements = q
            .OrderBy(l => l.Nom)       // ordenat per nom
            .Skip((pagina - 1) * mida)          // salta les pàgines anteriors
            .Take(mida)                         // agafa només una pàgina
            .ToList();                          // executa la consulta
        
        return (elements, total);
        
    }

    public LlocPublic Detall(int idLloc)
    {
        LlocPublic? lloc = _ctx.Llocs.FirstOrDefault(l => l.LlocID == idLloc); // aqui busco en la abse de datos el sitio
        if (lloc == null)
        {
            throw new NoTrobatException($"No existeix el lloc {idLloc}");
        }
        return lloc;
    }

    public Mitjanes PuntuacioMitjana(int idLloc)
    {
        IQueryable<Ressenya> q = _ctx.Ressenyes.Where(r => r.LlocId == idLloc); // busco las resenyas del el sitio con la id q m pide

        double? neteja = q.Average(r => (double?)r.Neteja); // en el resultado busco la media con el averege de el resultado
        double? olor = q.Average(r => (double?)r.Olor);// en el resultado busco la media con el averege de el resultado
        double? privacitat = q.Average(r => (double?)r.Privacitat);// en el resultado busco la media con el averege de el resultado

        double? global = q.Average(r => (double?)(r.Neteja + r.Olor + r.Privacitat) / 3); // busco el de los tres y lo calclo to y lo devuelvo
        
        return new Mitjanes(neteja, olor, privacitat, global); // creo un nuevo record de mitjanaes, el record esta creado arriba del archivo

    }
   
    
}