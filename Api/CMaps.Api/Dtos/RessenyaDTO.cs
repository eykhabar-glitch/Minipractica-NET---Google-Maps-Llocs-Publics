namespace CMaps.Api.Dtos;

public record RessenyaDTO(
    int Id,
    int LlocId,
    string NomUsuari,
    int Neteja,
    int Olor,
    int Privacitat,
    string? Comentari,
    DateTime Data,
    int VotsUtil,
    int VotsNoUtil,
    bool? ElMeuVot
);