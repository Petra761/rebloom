namespace Rebloom.Api.Services.Ia;

/// <summary>
/// Formatos de audio aceptados, por extensión del nombre del archivo. Cubren lo que graban los
/// navegadores (webm, ogg, mp4) y los formatos comunes que acepta Whisper.
/// </summary>
public static class FormatosAudio
{
    private static readonly Dictionary<string, string> Tipos = new(
        StringComparer.OrdinalIgnoreCase
    )
    {
        [".webm"] = "audio/webm",
        [".ogg"] = "audio/ogg",
        [".mp4"] = "audio/mp4",
        [".m4a"] = "audio/mp4",
        [".mp3"] = "audio/mpeg",
        [".mpeg"] = "audio/mpeg",
        [".mpga"] = "audio/mpeg",
        [".wav"] = "audio/wav",
        [".flac"] = "audio/flac",
    };

    public static bool EsSoportado(string? nombreArchivo) =>
        !string.IsNullOrWhiteSpace(nombreArchivo)
        && Tipos.ContainsKey(Path.GetExtension(nombreArchivo));

    public static string TipoMime(string nombreArchivo) =>
        Tipos.TryGetValue(Path.GetExtension(nombreArchivo), out var tipo)
            ? tipo
            : "application/octet-stream";
}
