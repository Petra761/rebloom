using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Rebloom.Api.Models;
using Rebloom.Api.Services.Ia;

namespace Rebloom.Tests.BaseDatos;

[Collection(ColeccionBaseDatos.Nombre)]
public class ClasificacionTests(ContenedorPostgres postgres) : IAsyncLifetime
{
    private readonly FabricaConBase fabrica = new(postgres.CadenaPara("clasificaciones"));
    private Usuario generador = null!;

    public async Task InitializeAsync()
    {
        await fabrica.MigrarAsync();
        generador = await fabrica.CrearUsuarioAsync(RolUsuario.Generator);
    }

    public Task DisposeAsync() => fabrica.DisposeAsync().AsTask();

    /// <summary>La API con el clasificador falso, o con uno de prueba si se pasa.</summary>
    private WebApplicationFactory<Program> ConClasificador(
        ClasificadorDePrueba? prueba = null,
        string? proveedor = null
    ) =>
        fabrica.WithWebHostBuilder(b =>
        {
            b.UseSetting(
                "IA_PROVEEDOR",
                proveedor
                    ?? (prueba is null ? ClasificadorFalso.Nombre : ClasificadorDePrueba.Nombre)
            );
            b.UseSetting("IA_TIEMPO_LIMITE_SEGUNDOS", "1");
            if (prueba is not null)
            {
                b.ConfigureTestServices(s =>
                    s.AddKeyedSingleton<IClasificadorMateriales>(
                        ClasificadorDePrueba.Nombre,
                        prueba
                    )
                );
            }
        });

    private static Task<HttpResponseMessage> ClasificarAsync(
        WebApplicationFactory<Program> api,
        Usuario usuario,
        object cuerpo,
        Guid? clave = null
    )
    {
        var cliente = api.CreateClient();
        var peticion = new HttpRequestMessage(HttpMethod.Post, "/api/ia/clasificaciones")
        {
            Content = JsonContent.Create(cuerpo),
        };
        peticion.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            FabricaConBase.TokenPara(usuario)
        );
        peticion.Headers.Add("Idempotency-Key", (clave ?? Guid.NewGuid()).ToString());
        return cliente.SendAsync(peticion);
    }

    private async Task<Guid> CrearFotoAsync(Usuario dueno)
    {
        var foto = new Foto
        {
            Id = Guid.NewGuid(),
            UsuarioId = dueno.Id,
            Contenido = [0xFF, 0xD8, 0xFF, 0xE0],
            Bytes = 4,
            CapturadaEn = DateTime.UtcNow,
        };
        await fabrica.ConBaseAsync(db =>
        {
            db.Fotos.Add(foto);
            return db.SaveChangesAsync();
        });
        return foto.Id;
    }

    private Task<int> ContarDeAsync(Usuario usuario) =>
        fabrica.ConBaseAsync(db =>
            db.ClasificacionesIa.CountAsync(c => c.SolicitadoPor == usuario.Id)
        );

    private static async Task<JsonElement> LeerAsync(HttpResponseMessage respuesta) =>
        await respuesta.Content.ReadFromJsonAsync<JsonElement>();

    private static async Task<string> CodigoAsync(HttpResponseMessage respuesta) =>
        (await LeerAsync(respuesta)).GetProperty("codigo").GetString()!;

    private static ResultadoClasificacion Resultado(
        ResultadoIa resultado = ResultadoIa.Ok,
        string material = "PET",
        decimal? confianza = 0.5m
    ) =>
        new(
            resultado,
            material,
            Contaminacion.Possible,
            confianza,
            "Botellas",
            ["Una observación"],
            "Una recomendación",
            "prueba/modelo",
            "no es json"
        );

    [Fact]
    public async Task ConElFalso_ClasificaLaFotoYGuardaQuienLaPidio()
    {
        await using var api = ConClasificador();
        var fotoId = await CrearFotoAsync(generador);

        var respuesta = await ClasificarAsync(api, generador, new { fotoId, idioma = "es" });

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var dto = await LeerAsync(respuesta);
        Assert.Equal("OK", dto.GetProperty("resultado").GetString());
        Assert.Equal("CARDBOARD", dto.GetProperty("material").GetString());
        Assert.Equal("NONE", dto.GetProperty("contaminacion").GetString());
        Assert.Equal(fotoId, dto.GetProperty("fotoId").GetGuid());
        Assert.Equal("falso/fijo", dto.GetProperty("modelo").GetString());
        Assert.Equal(
            "Cajas de cartón secas y aplastadas",
            dto.GetProperty("estadoVisual").GetString()
        );

        var id = dto.GetProperty("id").GetGuid();
        var guardada = await fabrica.ConBaseAsync(db =>
            db.ClasificacionesIa.SingleAsync(c => c.Id == id)
        );
        Assert.Equal(generador.Id, guardada.SolicitadoPor);
        Assert.Equal(TipoEntradaIa.Foto, guardada.TipoEntrada);
        Assert.Equal(Idioma.Es, guardada.IdiomaSolicitud);
        Assert.NotNull(guardada.LatenciaMs);
        Assert.NotNull(guardada.RespuestaCruda);
        Assert.Null(guardada.Decision);
    }

    [Fact]
    public async Task SoloConTextoEnIngles_DevuelveTextosEnIngles()
    {
        await using var api = ConClasificador();

        var respuesta = await ClasificarAsync(
            api,
            generador,
            new { descripcion = "8 cardboard boxes", idioma = "en" }
        );

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var dto = await LeerAsync(respuesta);
        Assert.Equal("Dry, flattened cardboard boxes", dto.GetProperty("estadoVisual").GetString());
        Assert.Equal(JsonValueKind.Null, dto.GetProperty("fotoId").ValueKind);
        var id = dto.GetProperty("id").GetGuid();
        var guardada = await fabrica.ConBaseAsync(db =>
            db.ClasificacionesIa.SingleAsync(c => c.Id == id)
        );
        Assert.Equal(TipoEntradaIa.Texto, guardada.TipoEntrada);
        Assert.Equal("8 cardboard boxes", guardada.TextoEntrada);
    }

    [Fact]
    public async Task ProveedorNoDisponible_Devuelve503YNoGuarda()
    {
        await using var api = ConClasificador(
            new ClasificadorDePrueba((_, _) => throw new IaNoDisponibleException("sin cuota"))
        );

        var respuesta = await ClasificarAsync(
            api,
            generador,
            new { descripcion = "x", idioma = "es" }
        );

        Assert.Equal(HttpStatusCode.ServiceUnavailable, respuesta.StatusCode);
        Assert.Equal("ia_no_disponible", await CodigoAsync(respuesta));
        Assert.Equal(0, await ContarDeAsync(generador));
    }

    [Fact]
    public async Task SinProveedorConfigurado_Devuelve503()
    {
        await using var api = ConClasificador(proveedor: "");

        var respuesta = await ClasificarAsync(
            api,
            generador,
            new { descripcion = "x", idioma = "es" }
        );

        Assert.Equal(HttpStatusCode.ServiceUnavailable, respuesta.StatusCode);
        Assert.Equal("ia_no_disponible", await CodigoAsync(respuesta));
    }

    [Fact]
    public async Task ClasificadorQueTardaMasDelLimite_Devuelve503YNoGuarda()
    {
        // Ignora el token a propósito: el servicio debe cortarlo igual.
        await using var api = ConClasificador(
            new ClasificadorDePrueba(
                async (_, _) =>
                {
                    await Task.Delay(TimeSpan.FromSeconds(5));
                    return Resultado();
                }
            )
        );

        var respuesta = await ClasificarAsync(
            api,
            generador,
            new { descripcion = "x", idioma = "es" }
        );

        Assert.Equal(HttpStatusCode.ServiceUnavailable, respuesta.StatusCode);
        Assert.Equal("ia_no_disponible", await CodigoAsync(respuesta));
        Assert.Equal(0, await ContarDeAsync(generador));
    }

    [Fact]
    public async Task MaterialFueraDelCatalogo_Devuelve503YNoGuarda()
    {
        await using var api = ConClasificador(
            new ClasificadorDePrueba((_, _) => Task.FromResult(Resultado(material: "VIDRIO")))
        );

        var respuesta = await ClasificarAsync(
            api,
            generador,
            new { descripcion = "x", idioma = "es" }
        );

        Assert.Equal(HttpStatusCode.ServiceUnavailable, respuesta.StatusCode);
        Assert.Equal(0, await ContarDeAsync(generador));
    }

    [Fact]
    public async Task ResultadoDistintoDeOk_GuardaUnknownYDescartaConfianzaInvalida()
    {
        await using var api = ConClasificador(
            new ClasificadorDePrueba(
                (_, _) =>
                    Task.FromResult(
                        Resultado(ResultadoIa.NeedNewPhoto, material: "PET", confianza: 1.7m)
                    )
            )
        );

        var respuesta = await ClasificarAsync(
            api,
            generador,
            new { descripcion = "x", idioma = "es" }
        );

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var dto = await LeerAsync(respuesta);
        Assert.Equal("NEED_NEW_PHOTO", dto.GetProperty("resultado").GetString());
        Assert.Equal("UNKNOWN", dto.GetProperty("material").GetString());
        Assert.Equal(JsonValueKind.Null, dto.GetProperty("confianza").ValueKind);

        // Una respuesta cruda que no es JSON se guarda como cadena JSON.
        var id = dto.GetProperty("id").GetGuid();
        var crudo = await fabrica.ConBaseAsync(db =>
            db.ClasificacionesIa.Where(c => c.Id == id).Select(c => c.RespuestaCruda).SingleAsync()
        );
        Assert.Equal("\"no es json\"", crudo);
    }

    [Fact]
    public async Task FotoDeOtroUsuario_Devuelve404()
    {
        await using var api = ConClasificador();
        var otro = await fabrica.CrearUsuarioAsync(RolUsuario.Generator);
        var fotoAjena = await CrearFotoAsync(otro);

        var respuesta = await ClasificarAsync(
            api,
            generador,
            new { fotoId = fotoAjena, idioma = "es" }
        );

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        Assert.Equal("no_encontrado", await CodigoAsync(respuesta));
    }

    [Fact]
    public async Task SinFotoNiDescripcion_Devuelve400()
    {
        await using var api = ConClasificador();

        var respuesta = await ClasificarAsync(api, generador, new { idioma = "es" });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var problema = await LeerAsync(respuesta);
        Assert.Equal("datos_invalidos", problema.GetProperty("codigo").GetString());
        var campos = problema
            .GetProperty("detalle")
            .GetProperty("campos")
            .EnumerateArray()
            .Select(c => c.GetString())
            .ToArray();
        Assert.Contains("fotoId", campos);
        Assert.Contains("descripcion", campos);
    }

    [Fact]
    public async Task Reciclador_Recibe403()
    {
        await using var api = ConClasificador();
        var reciclador = await fabrica.CrearUsuarioAsync(RolUsuario.Recycler);

        var respuesta = await ClasificarAsync(
            api,
            reciclador,
            new { descripcion = "x", idioma = "es" }
        );

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    [Fact]
    public async Task MismaClave_DevuelveLaMismaClasificacionSinRepetir()
    {
        await using var api = ConClasificador();
        var clave = Guid.NewGuid();
        var cuerpo = new { descripcion = "cajas", idioma = "es" };

        var primera = await LeerAsync(await ClasificarAsync(api, generador, cuerpo, clave));
        var segunda = await ClasificarAsync(api, generador, cuerpo, clave);

        Assert.Equal(HttpStatusCode.Created, segunda.StatusCode);
        Assert.Equal(
            primera.GetProperty("id").GetGuid(),
            (await LeerAsync(segunda)).GetProperty("id").GetGuid()
        );
        Assert.Equal(1, await ContarDeAsync(generador));
    }
}
