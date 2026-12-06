
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Rebloom.Api.Services.Ia;

public class GroqClient
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    private const string Endpoint = "chat/completions";

    public GroqClient(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<string> ClasificarAsync(
        string prompt,
        byte[]? imagen = null,
        string? mimeType = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prompt))
            throw new ArgumentException(
                "El prompt no puede estar vacío.",
                nameof(prompt));

        var apiKey = _configuration["GROQ_API_KEY"];
        var modelo = _configuration["GROQ_MODEL"];

        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException(
                "No está configurada la variable GROQ_API_KEY.");

        if (string.IsNullOrWhiteSpace(modelo))
            throw new InvalidOperationException(
                "No está configurada la variable GROQ_MODEL.");

        var contenido = new List<object>
        {
            new
            {
                type = "text",
                text = prompt
            }
        };

        if (imagen is not null)
        {
            if (imagen.Length == 0)
                throw new ArgumentException(
                    "La imagen está vacía.",
                    nameof(imagen));

            if (string.IsNullOrWhiteSpace(mimeType) ||
                !mimeType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "El MIME type de la imagen no es válido.",
                    nameof(mimeType));
            }

            var imagenBase64 = Convert.ToBase64String(imagen);
            var imagenUrl = $"data:{mimeType};base64,{imagenBase64}";

            contenido.Add(new
            {
                type = "image_url",
                image_url = new
                {
                    url = imagenUrl
                }
            });
        }

        var cuerpo = new
        {
            model = modelo,
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = contenido
                }
            },
            temperature = 0,
            response_format = new
            {
                type = "json_object"
            }
        };

        using var solicitud = new HttpRequestMessage(
            HttpMethod.Post,
            Endpoint);

        solicitud.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", apiKey);

        solicitud.Content = new StringContent(
            JsonSerializer.Serialize(cuerpo),
            Encoding.UTF8,
            "application/json");

        using var respuesta = await _httpClient.SendAsync(
            solicitud,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        var contenidoRespuesta = await respuesta.Content.ReadAsStringAsync(
            cancellationToken);

        if (!respuesta.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Groq respondió con HTTP {(int)respuesta.StatusCode}: " +
                contenidoRespuesta,
                null,
                respuesta.StatusCode);
        }

        try
        {
            using var documento = JsonDocument.Parse(contenidoRespuesta);

            var contenidoModelo = documento.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            if (string.IsNullOrWhiteSpace(contenidoModelo))
                throw new InvalidOperationException(
                    "Groq devolvió una respuesta vacía.");

            return contenidoModelo;
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException(
                "No se pudo interpretar la respuesta JSON de Groq.",
                ex);
        }
    }
}
