namespace CMaps.Api.Dtos;

public record UsuariDTO(
    int Id,
    string NomUsuari,
    DateTime DataRegistre,
    int Karma,
    int NumRessenyes,
    int NumLlocsCreats);