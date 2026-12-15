using CMaps.Data.Entitats;

namespace CMaps.Api.Dtos;

public record LlocDetallDTO(
    int Id,
    string Nom,
    string Adreca,
    double Latitud,
    double Longitud,
    TipusLloc Tipus,
    bool EsGratuit,
    decimal Preu,
    bool Accessible,
    bool TeCanviador,
    bool Unisex,
    string? Horari,
    Estat Estat,
    DateTime DataAlta,
    string NomZona,
    string NomCreador,
    double? NotaMitjana,
    int NumRessenyes,
    double? MitjanaNeteja,
    double? MitjanaOlor,
    double? MitjanaPrivacitat,
    double? MitjanaGlobal,
    List<string> Etiquetes
);