using System.Net;
using System.Text;
using Microsoft.Extensions.Configuration;
using Rebloom.Api.Models;
using Rebloom.Api.Services.Ia;

namespace Rebloom.Tests;

/// <summary>Transcriptor de Groq contra un servidor falso: sin red y sin clave real.</summary>
public class GroqTranscriptorTests
{
    [Fact]
    public async Task RespuestaValida_DevuelveTextoYEnviaModeloEIdioma()
    {
        var servidor = new ServidorFalso(HttpStatusCode.OK, """{"text":"  cajas de cartón "}""");

        var resultado = await Crear(servidor)
            .TranscribirAsync([1, 2, 3], "voz.webm", Idioma.En, default);

        Assert.Equal("cajas de cartón", resultado.Texto);
        Assert.Equal("groq/whisper-large-v3-turbo", resultado.Modelo);
        Assert.Contains("whisper-large-v3-turbo", servidor.Cuerpo);
        Assert.Contains("name=language", servidor.Cuerpo);
        Assert.Contains("\r\nen\r\n", servidor.Cuerpo);
        Assert.Equal("Bearer clave-prueba", servidor.Autorizacion);
    }

    [Theory]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.BadGateway)]
    public async Task GroqFalla_LanzaIaNoDisponible(HttpStatusCode estado)
    {
        var servidor = new ServidorFalso(estado, """{"error":"x"}""");

        await Assert.ThrowsAsync<IaNoDisponibleException>(() =>
            Crear(servidor).TranscribirAsync([1], "voz.webm", Idioma.Es, default)
        );
    }

    [Fact]
    public async Task RespuestaSinTexto_LanzaIaNoDisponible()
    {
        var servidor = new ServidorFalso(HttpStatusCode.OK, """{"otra":"cosa"}""");

        await Assert.ThrowsAsync<IaNoDisponibleException>(() =>
            Crear(servidor).TranscribirAsync([1], "voz.webm", Idioma.Es, default)
        );
    }

    [Fact]
    public async Task SinClave_LanzaIaNoDisponibleSinLlamarAGroq()
    {
        var servidor = new ServidorFalso(HttpStatusCode.OK, """{"text":"x"}""");

        await Assert.ThrowsAsync<IaNoDisponibleException>(() =>
            Crear(servidor, clave: "").TranscribirAsync([1], "voz.webm", Idioma.Es, default)
        );
        Assert.Null(servidor.Cuerpo);
    }

    private static GroqTranscriptionClient Crear(ServidorFalso servidor, string clave = "clave-prueba")
    {
        var configuracion = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["GROQ_API_KEY"] = clave })
            .Build();
        return new GroqTranscriptionClient(new HttpClient(servidor), configuracion);
    }

    private sealed class ServidorFalso(HttpStatusCode estado, string respuesta) : HttpMessageHandler
    {
        public string? Cuerpo { get; private set; }
        public string? Autorizacion { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage solicitud,
            CancellationToken cancelacion
        )
        {
            Cuerpo = await solicitud.Content!.ReadAsStringAsync(cancelacion);
            Autorizacion = solicitud.Headers.Authorization?.ToString();
            return new HttpResponseMessage(estado)
            {
                Content = new StringContent(respuesta, Encoding.UTF8, "application/json"),
            };
        }
    }
}
