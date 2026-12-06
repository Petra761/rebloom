using Rebloom.Api.Models;

namespace Rebloom.Api.Infraestructura;

/// <summary>Códigos del contrato para el resultado de la IA y la contaminación, y su conversión a enums.</summary>
public static class CodigosIa
{
    public static string DeResultado(ResultadoIa resultado) =>
        resultado switch
        {
            ResultadoIa.Ok => "OK",
            ResultadoIa.NeedNewPhoto => "NEED_NEW_PHOTO",
            ResultadoIa.Unrecognized => "UNRECOGNIZED",
            _ => throw new ArgumentOutOfRangeException(nameof(resultado), resultado, null),
        };

    /// <summary>Devuelve null si el código no es un resultado del contrato.</summary>
    public static ResultadoIa? AResultado(string? codigo) =>
        codigo switch
        {
            "OK" => ResultadoIa.Ok,
            "NEED_NEW_PHOTO" => ResultadoIa.NeedNewPhoto,
            "UNRECOGNIZED" => ResultadoIa.Unrecognized,
            _ => null,
        };

    public static string? DeContaminacion(Contaminacion? contaminacion) =>
        contaminacion switch
        {
            null => null,
            Contaminacion.None => "NONE",
            Contaminacion.Possible => "POSSIBLE",
            Contaminacion.Visible => "VISIBLE",
            _ => throw new ArgumentOutOfRangeException(nameof(contaminacion), contaminacion, null),
        };

    /// <summary>Devuelve null si el código no es una contaminación del contrato.</summary>
    public static Contaminacion? AContaminacion(string? codigo) =>
        codigo switch
        {
            "NONE" => Contaminacion.None,
            "POSSIBLE" => Contaminacion.Possible,
            "VISIBLE" => Contaminacion.Visible,
            _ => null,
        };
}
