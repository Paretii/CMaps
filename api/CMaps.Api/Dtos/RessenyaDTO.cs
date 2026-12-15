namespace CMaps.Api.Dtos;

public record RessenyaDTO(
    int Id,
    int Neteja,
    int Olor,
    int Privacitat,
    string? Comentari,
    DateTime Data,
    string Autor,       
    int VotsUtil,       
    int VotsNoUtil,      
    bool? ElMeuVot);     