using CMaps.Data.Entitats;
using CMaps.Data.Serveis;

namespace CMaps.Api.Dtos;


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
    string Zona,
    string Creador,
    Mitjanes Mitjanes,
    int NumRessenyes,
    List<string> Etiquetes);