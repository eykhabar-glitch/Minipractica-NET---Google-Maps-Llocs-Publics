using CMaps.Data.Entitats;

namespace CMaps.Api.Dtos;

public record LlocResumDTO(
    int Id,
    string Nom,
    double Latitud,
    double Longitud,
    TipusLloc Tipus,
    bool EsGratuit,
    bool Accessible,
    double? NotaMitjana,
    int NumRessenyes
);