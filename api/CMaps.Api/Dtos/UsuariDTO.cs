namespace CMaps.Api.Dtos;

// Usuari SENSE l'email (amaga dades) i amb 2 comptadors (camps calculats)
public record UsuariDTO(
    int Id,
    string NomUsuari,
    DateTime DataRegistre,
    int Karma,
    int NumRessenyes,
    int NumLlocsCreats);