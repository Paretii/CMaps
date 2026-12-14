using System.Text.Json.Serialization;

namespace CMaps.Data.Entitats;

using System.ComponentModel.DataAnnotations;

public class Zona
{
    [Key]
    [JsonPropertyName("id")]
    public int IdZona { get; set; }
    
    [Required, MaxLength(80)]
    public string Nom { get; set; } = null!;
    
    public Enums.TipusZona Tipus { get; set; }
    public int? IdZonaPare { get; set; }
    
    [JsonIgnore] public virtual Zona? ZonaPare { get; set;}
    public virtual List<Zona> Subzones { get; set; } = new();
    
    [JsonIgnore] public virtual List<LlocPublic> Llocs { get; set; } = new();
}