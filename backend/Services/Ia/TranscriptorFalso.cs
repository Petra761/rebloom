using Rebloom.Api.Models;

namespace Rebloom.Api.Services.Ia;

/// <summary>
/// Transcriptor fijo para integrar el frontend sin clave (<c>IA_PROVEEDOR=falso</c>).
/// Devuelve siempre la misma frase, en el idioma pedido.
/// </summary>
public class TranscriptorFalso : ITranscriptor
{
    public const string Nombre = "falso";
    public const string Modelo = "falso/fijo";

    public Task<ResultadoTranscripcion> TranscribirAsync(
        byte[] audio,
        string nombreArchivo,
        Idioma idioma,
        CancellationToken cancelacion
    )
    {
        var texto =
            idioma == Idioma.En
                ? "Eight dry cardboard boxes, flattened"
                : "Ocho cajas de cartón secas y aplastadas";
        return Task.FromResult(new ResultadoTranscripcion(texto, Modelo));
    }
}
