using CMaps.Data.Entitats;
using CMaps.Data.Serveis;

namespace CMaps.Api.Dtos;

public static class Mapejador
{
    public static LlocResumDTO ALlocResum(LlocPublic l) => new(
        l.LlocID,
        l.Nom,
        l.Ubicacio.Y, 
        l.Ubicacio.X, 
        l.Tipus,
        l.EsGratuit,
        l.Accessible,
        l.Ressenyes.Count == 0
            ? null
            : l.Ressenyes.Average(r => (r.Neteja + r.Olor + r.Privacitat) / 3.0),
        l.Ressenyes.Count);


    public static UsuariDTO AUsuari(UsuariService.UsuariResum u) => new(
        u.Usuari.UsuariID,
        u.Usuari.NomUsuari,
        u.Usuari.DataRegistre,
        u.Usuari.Karma,
        u.NumRessenyes,
        u.NumLlocsCreats);

    public static RessenyaDTO ARessenya(Ressenya r) => new(
        r.IdRessenya,
        r.Neteja,
        r.Olor,
        r.Privacitat,
        r.Comentari,
        r.Data,
        r.Usuari.NomUsuari, 
        0, 
        0, 
        null); 

    public static LlocDetallDTO ALlocDetall(LlocPublic l, Mitjanes m) => new(
        l.LlocID,
        l.Nom,
        l.Ubicacio.Y,
        l.Ubicacio.X,
        l.Adreca,
        l.Tipus,
        l.EsGratuit,
        l.Preu,
        l.Accessible,
        l.TeCanviador,
        l.Unisex,
        l.Horari,
        l.Estat,
        l.DataAlta,
        l.Zona.Nom, 
        l.Creador.NomUsuari, 
        m,
        l.Ressenyes.Count,
        new List<string>()); 
}