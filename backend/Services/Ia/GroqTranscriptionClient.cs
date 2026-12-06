using System.Net.Http.Headers;
using System.Text.Json;
using Rebloom.Api.Infraestructura;
using Rebloom.Api.Models;

namespace Rebloom.Api.Services.Ia;

/// <summary>
/// Transcriptor real con Whisper en Groq (<c>IA_PROVEEDOR=groq</c>). La clave se comprueba al
/// transcribir, no al crearse, para que los entornos sin clave sigan arrancando.
/// Todo fallo de Groq se informa como <see cref="IaNoDisponibleException"/>.
/// </summary>
public sealed class GroqTranscriptionClient(HttpClient http, IConfiguration configuracion)
    : ITranscriptor
{
    public const string Nombre = "groq";
    public const string ModeloPorDefecto = "whisper-large-v3-turbo";
    private const string Endpoint = "https://api.groq.com/openai/v1/audio/transcriptions";

    public async Task<ResultadoTranscripcion> TranscribirAsync(
        byte[] audio,
        string nombreArchivo,
        Idioma idioma,
        CancellationToken cancelacion
    )
    {
        var clave = configuracion["GROQ_API_KEY"]?.Trim();
        if (string.IsNullOrEmpty(clave))
        {
            throw new IaNoDisponibleException("No está configurada GROQ_API_KEY.");
        }
        var modelo = configuracion["GROQ_TRANSCRIPTION_MODEL"]?.Trim();
        if (string.IsNullOrEmpty(modelo))
        {
            modelo = ModeloPorDefecto;
        }

        using var solicitud = new HttpRequestMessage(HttpMethod.Post, Endpoint);
        solicitud.Headers.Authorization = new AuthenticationHeaderValue("Bearer", clave);

        var archivo = new ByteArrayContent(audio);
        archivo.Headers.ContentType = new MediaTypeHeaderValue(
            FormatosAudio.TipoMime(nombreArchivo)
        );
        solicitud.Content = new MultipartFormDataContent
        {
            { archivo, "file", Path.GetFileName(nombreArchivo) },
            { new StringContent(modelo), "model" },
            { new StringContent("json"), "response_format" },
            { new StringContent("0"), "temperature" },
            { new StringContent(Idiomas.DeIdioma(idioma)), "language" },
        };

        string contenido;
        try
        {
            using var respuesta = await http.SendAsync(solicitud, cancelacion);
            contenido = await respuesta.Content.ReadAsStringAsync(cancelacion);
            if (!respuesta.IsSuccessStatusCode)
            {
                throw new IaNoDisponibleException(
                    $"Groq respondió HTTP {(int)respuesta.StatusCode} al transcribir."
                );
            }
        }
        catch (OperationCanceledException) when (cancelacion.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException)
        {
            throw new IaNoDisponibleException("Groq no pudo transcribir el audio.", ex);
        }

        return new ResultadoTranscripcion(LeerTexto(contenido), $"groq/{modelo}");
    }

    /// <summary>
    /// Un texto vacío es válido (grabación en silencio): el frontend pide repetir.
    /// Una respuesta sin el campo <c>text</c> se trata como "IA no disponible".
    /// </summary>
    private static string LeerTexto(string contenido)
    {
        try
        {
            using var documento = JsonDocument.Parse(contenido);
            if (
                documento.RootElement.ValueKind == JsonValueKind.Object
                && documento.RootElement.TryGetProperty("text", out var texto)
                && texto.ValueKind == JsonValueKind.String
            )
            {
                return texto.GetString()!.Trim();
            }
        }
        catch (JsonException ex)
        {
            throw new IaNoDisponibleException("Groq devolvió un JSON inválido.", ex);
        }
        throw new IaNoDisponibleException("Groq devolvió una respuesta sin transcripción.");
    }
}
