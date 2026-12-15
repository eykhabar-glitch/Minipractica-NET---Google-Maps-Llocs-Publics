using CMaps.Api.Dtos;
using CMaps.Data.Entitats;
using CMaps.Data.Serveis;

namespace CMaps.Api;

public static class Mapejador
{
    public static LlocResumDTO ALlocResum(LlocPublic lloc)
    {
        var ressenyes = lloc.Ressenyes;

        double? notaMitjana = ressenyes.Count == 0 ? null: ressenyes.Average(r =>(r.Neteja + r.Olor + r.Privacitat) / 3.0);

        return new LlocResumDTO(
            lloc.LlocID,
            lloc.Nom,
            lloc.Latitud,
            lloc.Longitud,
            lloc.Tipus,
            lloc.EsGratuit,
            lloc.Accessible,
            notaMitjana,
            ressenyes.Count
        );
    }

    public static LlocDetallDTO ALlocDetall(LlocPublic lloc,Mitjanes mitjanes)
    {
        return new LlocDetallDTO(
            lloc.LlocID,
            lloc.Nom,
            lloc.Adreca,
            lloc.Latitud,
            lloc.Longitud,
            lloc.Tipus,
            lloc.EsGratuit,
            lloc.Preu,
            lloc.Accessible,
            lloc.TeCanviador,
            lloc.Unisex,
            lloc.Horari,
            lloc.Estat,
            lloc.DataAlta,
            lloc.Zona.Nom,
            lloc.Creador.NomUsuari,
            mitjanes.Global,
            lloc.Ressenyes.Count,
            mitjanes.Neteja,
            mitjanes.Olor,
            mitjanes.Privacitat,
            mitjanes.Global,
            new List<string>()
        );
    }

    public static RessenyaDTO ARessenya(Ressenya ressenya,bool? elMeuVot = null) 
    {
        return new RessenyaDTO(
            ressenya.IdRessenya,
            ressenya.LlocId,
            ressenya.Usuari.NomUsuari,
            ressenya.Neteja,
            ressenya.Olor,
            ressenya.Privacitat,
            ressenya.Comentari,
            ressenya.Data,
            0,
            0,
            elMeuVot
        );
    }

    public static UsuariDTO AUsuari(UsuariResum resum)
    {
        return new UsuariDTO(
            resum.Usuari.UsuariID,
            resum.Usuari.NomUsuari,
            resum.Usuari.Karma,
            resum.NumRessenyes,
            resum.NumLlocsCreats
        );
    }
}