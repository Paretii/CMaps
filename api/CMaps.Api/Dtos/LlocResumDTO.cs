using System.Text.Json.Serialization;
using CMaps.Data.Entitats;

namespace CMaps.Api.Dtos;

public record LlocResumDTO(
    int Id,
    string Nom,
    double Latitud,
    double Longitud,
    Enums.TipusLloc Tipus,
    bool EsGratuit,
    bool Accessible,
    double? NotaMitjana,
    int NumRessenyes
    );
    