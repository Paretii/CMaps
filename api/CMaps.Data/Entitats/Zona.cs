namespace CMaps.Data.Entitats;

using System.ComponentModel.DataAnnotations;

public class Zona
{
    [Key]
    public int IdZona { get; set; }
    
    [Required, MaxLength(80)]
    public string Nom { get; set; } = null!;
    
    public Enums.TipusZona Tipus { get; set; }
    public int? IdZonaPare { get; set; }
    public virtual Zona? ZonaPare { get; set;}
    public virtual List<Zona> Subzones { get; set; } = new();
    
    public virtual List<LlocPublic> Llocs { get; set; } = new();
}