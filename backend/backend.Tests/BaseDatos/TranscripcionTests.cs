using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Rebloom.Api.Models;
using Rebloom.Api.Services.Ia;

namespace Rebloom.Tests.BaseDatos;

[Collection(ColeccionBaseDatos.Nombre)]
public class TranscripcionTests(ContenedorPostgres postgres) : IAsyncLifetime
{
    private const string NombrePrueba = "prueba";
    private readonly FabricaConBase fabrica = new(postgres.CadenaPara("transcripciones"));
    private Usuario generador = null!;

    public async Task InitializeAsync()
    {
        await fabrica.MigrarAsync();
        generador = await fabrica.CrearUsuarioAsync(RolUsuario.Generator);
    }

    public Task DisposeAsync() => fabrica.DisposeAsync().AsTask();

    [Fact]
    public async Task ConElFalso_DevuelveTextoEnElIdiomaPedido()
    {
        var api = ConTranscriptor();

        var es = await TranscribirAsync(api, generador, Audio(), "voz.webm", "es");
        var en = await TranscribirAsync(api, generador, Audio(), "voz.ogg", "en");

        Assert.Equal(HttpStatusCode.OK, es.StatusCode);
        var dto = await LeerAsync(es);
        Assert.Equal("Ocho cajas de cartón secas y aplastadas", dto.GetProperty("texto").GetString());
        Assert.Equal("es", dto.GetProperty("idioma").GetString());
        Assert.Equal("falso/fijo", dto.GetProperty("modelo").GetString());
        Assert.Equal(
            "Eight dry cardboard boxes, flattened",
            (await LeerAsync(en)).GetProperty("texto").GetString()
        );
    }

    [Fact]
    public async Task FormatoEIdiomaInvalidos_Devuelve400ConAmbosCampos()
    {
        var respuesta = await TranscribirAsync(
            ConTranscriptor(),
            generador,
            Audio(),
            "voz.txt",
            "fr"
        );

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var problema = await LeerAsync(respuesta);
        Assert.Equal("datos_invalidos", problema.GetProperty("codigo").GetString());
        var campos = problema
            .GetProperty("detalle")
            .GetProperty("campos")
            .EnumerateArray()
            .Select(c => c.GetString()!)
            .ToArray();
        Assert.Equal(["audio", "idioma"], campos);
    }

    [Fact]
    public async Task SinAudio_Devuelve400()
    {
        var respuesta = await TranscribirAsync(ConTranscriptor(), generador, null, null, "es");

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Equal("datos_invalidos", await CodigoAsync(respuesta));
    }

    [Fact]
    public async Task AudioDeMasDe10MB_Devuelve413()
    {
        var grande = new byte[10 * 1024 * 1024 + 1];

        var respuesta = await TranscribirAsync(
            ConTranscriptor(),
            generador,
            grande,
            "voz.webm",
            "es"
        );

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, respuesta.StatusCode);
        Assert.Equal("audio_muy_grande", await CodigoAsync(respuesta));
    }

    [Fact]
    public async Task ProveedorNoDisponible_Devuelve503()
    {
        var api = ConTranscriptor(
            new TranscriptorDePrueba((_, _) => throw new IaNoDisponibleException("sin cuota"))
        );

        var respuesta = await TranscribirAsync(api, generador, Audio(), "voz.webm", "es");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, respuesta.StatusCode);
        Assert.Equal("ia_no_disponible", await CodigoAsync(respuesta));
    }

    [Fact]
    public async Task TranscriptorQueTardaMasDelLimite_Devuelve503()
    {
        var api = ConTranscriptor(
            new TranscriptorDePrueba(
                async (_, cancelacion) =>
                {
                    await Task.Delay(TimeSpan.FromSeconds(10), cancelacion);
                    return new ResultadoTranscripcion("tarde", "prueba/lento");
                }
            )
        );

        var respuesta = await TranscribirAsync(api, generador, Audio(), "voz.webm", "es");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, respuesta.StatusCode);
        Assert.Equal("ia_no_disponible", await CodigoAsync(respuesta));
    }

    [Fact]
    public async Task SinProveedorConfigurado_Devuelve503()
    {
        var respuesta = await TranscribirAsync(
            ConTranscriptor(proveedor: ""),
            generador,
            Audio(),
            "voz.webm",
            "es"
        );

        Assert.Equal(HttpStatusCode.ServiceUnavailable, respuesta.StatusCode);
        Assert.Equal("ia_no_disponible", await CodigoAsync(respuesta));
    }

    [Fact]
    public async Task Reciclador_Devuelve403()
    {
        var reciclador = await fabrica.CrearUsuarioAsync(RolUsuario.Recycler);

        var respuesta = await TranscribirAsync(
            ConTranscriptor(),
            reciclador,
            Audio(),
            "voz.webm",
            "es"
        );

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    /// <summary>La API con el transcriptor falso, o con uno de prueba si se pasa.</summary>
    private WebApplicationFactory<Program> ConTranscriptor(
        TranscriptorDePrueba? prueba = null,
        string? proveedor = null
    ) =>
        fabrica.WithWebHostBuilder(b =>
        {
            b.UseSetting(
                "IA_PROVEEDOR",
                proveedor ?? (prueba is null ? TranscriptorFalso.Nombre : NombrePrueba)
            );
            b.UseSetting("IA_TIEMPO_LIMITE_SEGUNDOS", "1");
            if (prueba is not null)
            {
                b.ConfigureTestServices(s =>
                    s.AddKeyedSingleton<ITranscriptor>(NombrePrueba, prueba)
                );
            }
        });

    private static byte[] Audio() => [0x1A, 0x45, 0xDF, 0xA3, 0x01];

    private static Task<HttpResponseMessage> TranscribirAsync(
        WebApplicationFactory<Program> api,
        Usuario usuario,
        byte[]? audio,
        string? nombre,
        string idioma
    )
    {
        var formulario = new MultipartFormDataContent { { new StringContent(idioma), "idioma" } };
        if (audio is not null)
        {
            var archivo = new ByteArrayContent(audio);
            archivo.Headers.ContentType = new MediaTypeHeaderValue("audio/webm");
            formulario.Add(archivo, "audio", nombre!);
        }
        var peticion = new HttpRequestMessage(HttpMethod.Post, "/api/ia/transcripciones")
        {
            Content = formulario,
        };
        peticion.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            FabricaConBase.TokenPara(usuario)
        );
        peticion.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());
        return api.CreateClient().SendAsync(peticion);
    }

    private static async Task<JsonElement> LeerAsync(HttpResponseMessage respuesta) =>
        JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync()).RootElement;

    private static async Task<string> CodigoAsync(HttpResponseMessage respuesta) =>
        (await LeerAsync(respuesta)).GetProperty("codigo").GetString()!;

    private sealed class TranscriptorDePrueba(
        Func<byte[], CancellationToken, Task<ResultadoTranscripcion>> responder
    ) : ITranscriptor
    {
        public Task<ResultadoTranscripcion> TranscribirAsync(
            byte[] audio,
            string nombreArchivo,
            Idioma idioma,
            CancellationToken cancelacion
        ) => responder(audio, cancelacion);
    }
}
