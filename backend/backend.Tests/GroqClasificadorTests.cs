using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;
using Rebloom.Api.Models;
using Rebloom.Api.Services.Ia;

namespace Rebloom.Tests;

/// <summary>Clasificador de Groq contra un servidor falso: sin red, sin clave real y sin base.</summary>
public class GroqClasificadorTests : IDisposable
{
    private const string Valida = """
        {"resultado":"OK","material":"PET","contaminacion":"POSSIBLE","estadoVisual":"Botellas",
         "confianza":0.8,"observaciones":["Tapas puestas"],"recomendacion":"Quita las tapas"}
        """;

    private readonly string _raiz = Directory.CreateTempSubdirectory("rebloom-plantillas").FullName;

    public GroqClasificadorTests()
    {
        foreach (var idioma in new[] { "es", "en" })
        {
            Directory.CreateDirectory(Path.Combine(_raiz, "Plantillas", idioma));
            File.WriteAllText(
                Path.Combine(_raiz, "Plantillas", idioma, "clasificacion-residuos.md"),
                $"plantilla-{idioma}"
            );
        }
    }

    public void Dispose() => Directory.Delete(_raiz, recursive: true);

    [Fact]
    public async Task RespuestaValida_SeConvierteConModeloDeGroq()
    {
        var servidor = new ServidorFalso((HttpStatusCode.OK, Envolver(Valida)));

        var resultado = await Crear(servidor)
            .ClasificarAsync(
                new EntradaClasificacion([0xFF, 0xD8, 0xFF], null, Idioma.Es),
                default
            );

        Assert.Equal(ResultadoIa.Ok, resultado.Resultado);
        Assert.Equal("PET", resultado.Material);
        Assert.Equal(Contaminacion.Possible, resultado.Contaminacion);
        Assert.Equal(0.8m, resultado.Confianza);
        Assert.Equal(["Tapas puestas"], resultado.Observaciones);
        Assert.Equal("groq/modelo-prueba", resultado.Modelo);
        Assert.Contains("data:image/jpeg;base64,", servidor.Cuerpos[0]);
        Assert.Contains("plantilla-es", servidor.Cuerpos[0]);
    }

    [Fact]
    public async Task SoloDescripcionEnIngles_UsaPlantillaEnSinImagen()
    {
        var servidor = new ServidorFalso((HttpStatusCode.OK, Envolver(Valida)));

        await Crear(servidor)
            .ClasificarAsync(new EntradaClasificacion(null, "plastic bottles", Idioma.En), default);

        Assert.Contains("plantilla-en", servidor.Cuerpos[0]);
        Assert.Contains("USER-DECLARED INFORMATION", servidor.Cuerpos[0]);
        Assert.Contains("plastic bottles", servidor.Cuerpos[0]);
        Assert.DoesNotContain("image_url", servidor.Cuerpos[0]);
    }

    [Theory]
    [InlineData(Idioma.Es, "NO SE ADJUNTÓ FOTOGRAFÍA")]
    [InlineData(Idioma.En, "NO PHOTO WAS ATTACHED")]
    public async Task SinFoto_PideClasificarSoloConLaDescripcion(Idioma idioma, string aviso)
    {
        var servidor = new ServidorFalso((HttpStatusCode.OK, Envolver(Valida)));

        await Crear(servidor)
            .ClasificarAsync(new EntradaClasificacion(null, "botellas PET", idioma), default);

        Assert.Contains(aviso, LeerPrompt(servidor.Cuerpos[0]));
    }

    [Fact]
    public async Task ConFoto_NoAgregaElAvisoDeSoloTexto()
    {
        var servidor = new ServidorFalso((HttpStatusCode.OK, Envolver(Valida)));

        await Crear(servidor)
            .ClasificarAsync(
                new EntradaClasificacion([0xFF, 0xD8, 0xFF], "botellas PET", Idioma.Es),
                default
            );

        Assert.DoesNotContain("NO SE ADJUNTÓ FOTOGRAFÍA", LeerPrompt(servidor.Cuerpos[0]));
    }

    /// <summary>El cuerpo va en JSON con escapes (Ó = Ó): se busca en el texto decodificado.</summary>
    private static string LeerPrompt(string cuerpo) => Regex.Unescape(cuerpo);

    [Theory]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.InternalServerError)]
    public async Task GroqFalla_LanzaIaNoDisponible(HttpStatusCode estado)
    {
        var servidor = new ServidorFalso((estado, """{"error":"x"}"""));

        await Assert.ThrowsAsync<IaNoDisponibleException>(() =>
            Crear(servidor)
                .ClasificarAsync(new EntradaClasificacion(null, "cartón", Idioma.Es), default)
        );
    }

    [Fact]
    public async Task SinClave_LanzaIaNoDisponible()
    {
        var servidor = new ServidorFalso((HttpStatusCode.OK, Envolver(Valida)));

        await Assert.ThrowsAsync<IaNoDisponibleException>(() =>
            Crear(servidor, clave: "")
                .ClasificarAsync(new EntradaClasificacion(null, "cartón", Idioma.Es), default)
        );
        Assert.Empty(servidor.Cuerpos);
    }

    [Fact]
    public async Task FueraDelEsquemaUnaVez_ReintentaYDevuelveLaSegunda()
    {
        var servidor = new ServidorFalso(
            (HttpStatusCode.OK, Envolver("""{"resultado":"OK"}""")),
            (HttpStatusCode.OK, Envolver(Valida))
        );

        var resultado = await Crear(servidor)
            .ClasificarAsync(new EntradaClasificacion(null, "botellas", Idioma.Es), default);

        Assert.Equal(2, servidor.Cuerpos.Count);
        Assert.Equal("PET", resultado.Material);
    }

    [Fact]
    public async Task FueraDelEsquemaDosVeces_DevuelveUnrecognized()
    {
        var malo = Envolver("no es json");
        var servidor = new ServidorFalso((HttpStatusCode.OK, malo), (HttpStatusCode.OK, malo));

        var resultado = await Crear(servidor)
            .ClasificarAsync(new EntradaClasificacion(null, "botellas", Idioma.Es), default);

        Assert.Equal(2, servidor.Cuerpos.Count);
        Assert.Equal(ResultadoIa.Unrecognized, resultado.Resultado);
        Assert.Equal("UNKNOWN", resultado.Material);
        Assert.Equal("no es json", resultado.RespuestaCruda);
    }

    [Fact]
    public async Task SinPlantilla_LanzaErrorClaro()
    {
        File.Delete(Path.Combine(_raiz, "Plantillas", "en", "clasificacion-residuos.md"));
        var servidor = new ServidorFalso((HttpStatusCode.OK, Envolver(Valida)));

        var error = await Assert.ThrowsAsync<FileNotFoundException>(() =>
            Crear(servidor)
                .ClasificarAsync(new EntradaClasificacion(null, "cardboard", Idioma.En), default)
        );
        Assert.Contains("'en'", error.Message);
    }

    private GroqClasificadorMaterialesService Crear(
        ServidorFalso servidor,
        string clave = "clave-prueba"
    )
    {
        var configuracion = new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["GROQ_API_KEY"] = clave,
                    ["GROQ_MODEL"] = "modelo-prueba",
                }
            )
            .Build();
        var http = new HttpClient(servidor) { BaseAddress = new Uri("https://groq.prueba/v1/") };
        return new GroqClasificadorMaterialesService(
            new GroqClient(http, configuracion),
            new PromptProvider(new EntornoFalso(_raiz)),
            configuracion,
            NullLogger<GroqClasificadorMaterialesService>.Instance
        );
    }

    /// <summary>Respuesta de chat/completions con el texto del modelo dentro.</summary>
    private static string Envolver(string contenido) =>
        JsonSerializer.Serialize(
            new { choices = new[] { new { message = new { content = contenido } } } }
        );

    private sealed class ServidorFalso(params (HttpStatusCode Estado, string Cuerpo)[] respuestas)
        : HttpMessageHandler
    {
        public List<string> Cuerpos { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage solicitud,
            CancellationToken cancelacion
        )
        {
            Cuerpos.Add(await solicitud.Content!.ReadAsStringAsync(cancelacion));
            var (estado, cuerpo) = respuestas[Math.Min(Cuerpos.Count, respuestas.Length) - 1];
            return new HttpResponseMessage(estado)
            {
                Content = new StringContent(cuerpo, Encoding.UTF8, "application/json"),
            };
        }
    }

    private sealed class EntornoFalso(string raiz) : IWebHostEnvironment
    {
        public string ContentRootPath { get; set; } = raiz;
        public string WebRootPath { get; set; } = raiz;
        public string ApplicationName { get; set; } = "Rebloom.Tests";
        public string EnvironmentName { get; set; } = "Testing";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
    }
}
