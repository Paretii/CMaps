using CMaps.Data.Entitats;

namespace CMaps.Data.Serveis;

public class UsuariService
{
   public record UsuariResum(Usuari Usuari, int NumRessenyes, int NumLlocsCreats);
  
   private readonly CMapsContext _ctx;

   public UsuariService(CMapsContext ctx)
   {
      _ctx = ctx;
   }

   public List<UsuariResum> Llistat()
   {
      return _ctx.Usuaris
         .Select( u => new UsuariResum(
            u,
            u.Ressenyes.Count,
            u.LlocsCreats.Count))
         .ToList();
   }
   public bool Existeix(int idUsuari)
   {
      return _ctx.Usuaris.Any(u => u.UsuariID == idUsuari);
   }
}