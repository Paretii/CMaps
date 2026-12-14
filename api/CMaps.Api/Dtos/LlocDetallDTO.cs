using CMaps.Data.Entitats;
using CMaps.Data.Serveis;

namespace CMaps.Api.Dtos;

// Tot el lloc + zona i creador (combina taules) + mitjanes (calculat)

public record LlocDetallDTO(
    int Id,
    string Nom,
    double Latitud,
    double Longitud,
    string Adreca,
    Enums.TipusLloc Tipus,
    bool EsGratuit,
    decimal Preu,
    bool Accessible,
    bool TeCanviador,
    bool Unisex,
    string? Horari,
    Enums.Estat Estat,
    DateTime DataAlta,
    string Zona,              // l.Zona.Nom
    string Creador,           // l.Creador.NomUsuari
    Mitjanes Mitjanes,        // llocs.PuntuacioMitjana(id)
    int NumRessenyes,         // l.Ressenyes.Count
    List<string> Etiquetes);  // de moment, []