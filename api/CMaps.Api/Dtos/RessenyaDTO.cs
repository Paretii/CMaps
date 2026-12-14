namespace CMaps.Api.Dtos;

// La ressenya amb el NOM de l'autor (combina taules) en lloc de l'UsuariID
public record RessenyaDTO(
    int Id,
    int Neteja,
    int Olor,
    int Privacitat,
    string? Comentari,
    DateTime Data,
    string Autor,        // r.Usuari.NomUsuari
    int VotsUtil,        // de moment, 0
    int VotsNoUtil,      // de moment, 0
    bool? ElMeuVot);     // de moment, null