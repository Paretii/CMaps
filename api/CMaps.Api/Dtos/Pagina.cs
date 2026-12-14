using System.Text.Json.Serialization;

namespace CMaps.Api.Dtos;

public record Pagina<T>(
    [property: JsonPropertyName("pagina")] int NumPagina,
    int Mida,
    int Total,
    List<T> Elements);