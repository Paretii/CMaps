using System.ComponentModel.DataAnnotations;

namespace CMaps.Api.Dtos;

public class RessenyaCreateDTO
{
    [Range(1, 5)] public int Neteja { get; set; }
    [Range(1, 5)] public int Olor { get; set; }
    [Range(1, 5)] public int Privacitat { get; set; }
    [MaxLength(500)] public string? Comentari { get; set; }
}

