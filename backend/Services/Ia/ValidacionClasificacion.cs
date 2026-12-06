
using System.Text.Json;

namespace Rebloom.Api.Services.Ia;

public static class ValidacionClasificacion
{
    private static readonly HashSet<string> Materiales =
    [
        "PET",
        "CARDBOARD",
        "MIXED",
        "CONTAMINATED",
        "UNKNOWN"
    ];

    private static readonly HashSet<string> Contaminaciones =
    [
        "NONE",
        "POSSIBLE",
        "VISIBLE"
    ];

    private static readonly HashSet<string> Resultados =
    [
        "OK",
        "NEED_NEW_PHOTO",
        "UNRECOGNIZED"
    ];

    public static JsonDocument Validar(string respuestaJson)
    {
        if (string.IsNullOrWhiteSpace(respuestaJson))
        {
            throw new ArgumentException(
                "La respuesta de la IA está vacía.",
                nameof(respuestaJson));
        }

        JsonDocument documento;

        try
        {
            documento = JsonDocument.Parse(respuestaJson);
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException(
                "La IA devolvió un JSON inválido.",
                ex);
        }

        try
        {
            var raiz = documento.RootElement;

            if (raiz.ValueKind != JsonValueKind.Object)
                throw new InvalidOperationException(
                    "La respuesta debe ser un objeto JSON.");

            ValidarPropiedades(raiz);

            var resultado = ObtenerTexto(raiz, "resultado");
            var material = ObtenerTexto(raiz, "material");
            var contaminacion = ObtenerTextoOpcional(raiz, "contaminacion");

            if (!Resultados.Contains(resultado))
                throw new InvalidOperationException(
                    $"Resultado no permitido: {resultado}");

            if (!Materiales.Contains(material))
                throw new InvalidOperationException(
                    $"Material no permitido: {material}");

            if (contaminacion is not null &&
                !Contaminaciones.Contains(contaminacion))
            {
                throw new InvalidOperationException(
                    $"Nivel de contaminación no permitido: {contaminacion}");
            }

            if (resultado != "OK" && material != "UNKNOWN")
                throw new InvalidOperationException(
                    "Cuando el resultado no es OK, el material debe ser UNKNOWN.");

            if (resultado == "OK" && material == "UNKNOWN")
                throw new InvalidOperationException(
                    "Cuando el resultado es OK, debe identificarse un material.");

            ValidarEstadoVisual(raiz);
            ValidarConfianza(raiz);
            ValidarObservaciones(raiz);
            ValidarRecomendacion(raiz);

            return documento;
        }
        catch
        {
            documento.Dispose();
            throw;
        }
    }

    private static void ValidarPropiedades(JsonElement raiz)
    {
        string[] propiedadesEsperadas =
        [
            "resultado",
            "material",
            "contaminacion",
            "estadoVisual",
            "confianza",
            "observaciones",
            "recomendacion"
        ];

        var propiedades = raiz.EnumerateObject().ToList();

        if (propiedades.Count != propiedadesEsperadas.Length)
            throw new InvalidOperationException(
                "La respuesta contiene propiedades faltantes o adicionales.");

        foreach (var propiedad in propiedades)
        {
            if (!propiedadesEsperadas.Contains(propiedad.Name))
                throw new InvalidOperationException(
                    $"Propiedad no permitida: {propiedad.Name}");
        }

        foreach (var esperada in propiedadesEsperadas)
        {
            if (!raiz.TryGetProperty(esperada, out _))
                throw new InvalidOperationException(
                    $"Falta la propiedad obligatoria: {esperada}");
        }
    }

    private static string ObtenerTexto(JsonElement raiz, string propiedad)
    {
        if (!raiz.TryGetProperty(propiedad, out var valor) ||
            valor.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(valor.GetString()))
        {
            throw new InvalidOperationException(
                $"La propiedad '{propiedad}' debe contener texto.");
        }

        return valor.GetString()!;
    }

    private static string? ObtenerTextoOpcional(
        JsonElement raiz,
        string propiedad)
    {
        var valor = raiz.GetProperty(propiedad);

        if (valor.ValueKind == JsonValueKind.Null)
            return null;

        if (valor.ValueKind != JsonValueKind.String)
            throw new InvalidOperationException(
                $"La propiedad '{propiedad}' debe ser texto o null.");

        return valor.GetString();
    }

    private static void ValidarEstadoVisual(JsonElement raiz)
    {
        var valor = raiz.GetProperty("estadoVisual");

        if (valor.ValueKind != JsonValueKind.Null &&
            (valor.ValueKind != JsonValueKind.String ||
             string.IsNullOrWhiteSpace(valor.GetString())))
        {
            throw new InvalidOperationException(
                "estadoVisual debe ser texto o null.");
        }
    }

    private static void ValidarConfianza(JsonElement raiz)
    {
        var valor = raiz.GetProperty("confianza");

        if (valor.ValueKind == JsonValueKind.Null)
            return;

        if (valor.ValueKind != JsonValueKind.Number ||
            !valor.TryGetDecimal(out var confianza) ||
            confianza < 0 ||
            confianza > 1)
        {
            throw new InvalidOperationException(
                "confianza debe ser un número entre 0 y 1 o null.");
        }
    }

    private static void ValidarObservaciones(JsonElement raiz)
    {
        var valor = raiz.GetProperty("observaciones");

        if (valor.ValueKind != JsonValueKind.Array)
            throw new InvalidOperationException(
                "observaciones debe ser una lista de textos.");

        foreach (var observacion in valor.EnumerateArray())
        {
            if (observacion.ValueKind != JsonValueKind.String ||
                string.IsNullOrWhiteSpace(observacion.GetString()))
            {
                throw new InvalidOperationException(
                    "Cada observación debe contener texto.");
            }
        }
    }

    private static void ValidarRecomendacion(JsonElement raiz)
    {
        var valor = raiz.GetProperty("recomendacion");

        if (valor.ValueKind != JsonValueKind.Null &&
            (valor.ValueKind != JsonValueKind.String ||
             string.IsNullOrWhiteSpace(valor.GetString())))
        {
            throw new InvalidOperationException(
                "recomendacion debe ser texto o null.");
        }
    }
}
