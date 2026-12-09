using CMaps.Data.Entitats;

namespace CMaps.Data.Serveis;

public class ZonaService
{
    private readonly CMapsContext _ctx;

    public ZonaService(CMapsContext ctx)
    {
        _ctx = ctx;
    }

    public List<Zona> Arrels()
    {
        return _ctx.Zones
            .Where(z => z.IdZonaPare == null)
            .ToList();
    }
}