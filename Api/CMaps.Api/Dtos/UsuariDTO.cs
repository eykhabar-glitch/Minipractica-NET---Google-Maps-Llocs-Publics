namespace CMaps.Api.Dtos;

public record UsuariDTO(
    int Id,
    string NomUsuari,
    int Karma,
    int NumRessenyes,
    int NumLlocsCreats
);