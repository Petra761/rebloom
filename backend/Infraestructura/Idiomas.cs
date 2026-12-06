using Rebloom.Api.Models;

namespace Rebloom.Api.Infraestructura;

/// <summary>Idiomas del contrato (<c>es</c>, <c>en</c>) y su conversión al enum <see cref="Idioma"/>.</summary>
public static class Idiomas
{
    public const string Espanol = "es";
    public const string Ingles = "en";

    public static string DeIdioma(Idioma idioma) =>
        idioma switch
        {
            Idioma.En => Ingles,
            _ => Espanol,
        };

    /// <summary>Devuelve null si el código no es un idioma del contrato.</summary>
    public static Idioma? AIdioma(string? codigo) =>
        codigo switch
        {
            Espanol => Idioma.Es,
            Ingles => Idioma.En,
            _ => null,
        };
}
