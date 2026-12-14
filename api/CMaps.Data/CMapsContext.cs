using CMaps.Data.Entitats;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data;

public class CMapsContext : DbContext
{
    // Consola
    public CMapsContext()
    {
    }

    // API (part 2)
    public CMapsContext(DbContextOptions<CMapsContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder o)
    {
        if (o.IsConfigured) return;
        // Variant A
        o.UseSqlServer(
                @"Server=(localdb)\mssqllocaldb;Database=CMaps;"
                + "Trusted_Connection=True",
                sql => sql.UseNetTopologySuite())
            .UseLazyLoadingProxies();
    }

    public DbSet<Usuari> Usuaris => Set<Usuari>();
    public DbSet<Zona> Zones => Set<Zona>();
    public DbSet<LlocPublic> Llocs => Set<LlocPublic>();
    public DbSet<Ressenya> Ressenyes => Set<Ressenya>();

    // Totes les dates en UTC
    protected override void ConfigureConventions(
        ModelConfigurationBuilder b)
        => b.Properties<DateTime>().HaveConversion<UtcConverter>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        //Recursiva
        mb.Entity<Zona>()
            .HasOne<Zona>(z => z.ZonaPare)
            .WithMany(z => z.Subzones)
            .HasForeignKey(z => z.IdZonaPare)
            .OnDelete(DeleteBehavior.Restrict);
        
        mb.Entity<Ressenya>()
            .HasOne(r => r.Usuari)
            .WithMany(u => u.Ressenyes)
            .HasForeignKey(r => r.UsuariID)
            .OnDelete(DeleteBehavior.Restrict); 
        
        // Índexs únics
        
        mb.Entity<Usuari>().HasIndex(u => u.NomUsuari).IsUnique();
        mb.Entity<Usuari>().HasIndex(u => u.Email).IsUnique();
        mb.Entity<Ressenya>().HasIndex(r => new { r.LlocId, IdUsuari = r.UsuariID }).IsUnique();

        // Enums a text
        
        mb.Entity<Zona>().Property(z => z.Tipus).HasConversion<string>();
        mb.Entity<LlocPublic>().Property(l => l.Tipus).HasConversion<string>();
        mb.Entity<LlocPublic>().Property(l => l.Estat).HasConversion<string>();

        // Ubicació (variant A)
        
        mb.Entity<LlocPublic>().Property(l => l.Ubicacio).HasColumnType("geography");

        // Precisió del preu
        
        mb.Entity<LlocPublic>().Property(l => l.Preu).HasPrecision(4, 2);
        
        Seed.Aplicar(mb);   // Bloc 2
    }
}