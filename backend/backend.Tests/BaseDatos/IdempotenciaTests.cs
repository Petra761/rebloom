using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Rebloom.Api.Models;

namespace Rebloom.Tests.BaseDatos;

[Collection(ColeccionBaseDatos.Nombre)]
public class IdempotenciaTests(ContenedorPostgres postgres) : IAsyncLifetime
{
    private readonly FabricaConBase fabrica = new(postgres.CadenaPara("idempotencia"));
    private HttpClient cliente = null!;

    public async Task InitializeAsync()
    {
        await fabrica.MigrarAsync();
        var usuario = await fabrica.CrearUsuarioAsync(RolUsuario.Generator);
        cliente = fabrica.CreateClient();
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            FabricaConBase.TokenPara(usuario)
        );
    }

    public Task DisposeAsync()
    {
        cliente.Dispose();
        return fabrica.DisposeAsync().AsTask();
    }

    private Task<HttpResponseMessage> EnviarAsync(
        string clave,
        object cuerpo,
        string ruta = "/api/pruebas/eco"
    )
    {
        var peticion = new HttpRequestMessage(HttpMethod.Post, ruta)
        {
            Content = JsonContent.Create(cuerpo),
        };
        peticion.Headers.Add("Idempotency-Key", clave);
        return cliente.SendAsync(peticion);
    }

    private static async Task<JsonElement> LeerAsync(HttpResponseMessage respuesta) =>
        await respuesta.Content.ReadFromJsonAsync<JsonElement>();

    [Fact]
    public async Task Reintento_DevuelveLaRespuestaGuardadaSinRepetir()
    {
        var clave = Guid.NewGuid().ToString();

        var primera = await EnviarAsync(clave, new { texto = "hola" });
        var antes = EcoController.Ejecuciones;
        var segunda = await EnviarAsync(clave, new { texto = "hola" });

        Assert.Equal(HttpStatusCode.Created, primera.StatusCode);
        Assert.Equal(HttpStatusCode.Created, segunda.StatusCode);
        Assert.Equal(antes, EcoController.Ejecuciones);
        Assert.Equal(
            (await LeerAsync(primera)).GetProperty("id").GetString(),
            (await LeerAsync(segunda)).GetProperty("id").GetString()
        );
        var guardadas = await fabrica.ConBaseAsync(db =>
            db.ClavesIdempotencia.CountAsync(c => c.Clave == Guid.Parse(clave))
        );
        Assert.Equal(1, guardadas);
    }

    [Fact]
    public async Task MismaClaveConOtroCuerpo_Responde409()
    {
        var clave = Guid.NewGuid().ToString();
        await EnviarAsync(clave, new { texto = "uno" });

        var respuesta = await EnviarAsync(clave, new { texto = "dos" });

        Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
        Assert.Equal(
            "clave_en_uso",
            (await LeerAsync(respuesta)).GetProperty("codigo").GetString()
        );
    }

    [Fact]
    public async Task SinEncabezado_Responde400ConElCampo()
    {
        var respuesta = await cliente.PostAsJsonAsync("/api/pruebas/eco", new { texto = "hola" });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var cuerpo = await LeerAsync(respuesta);
        Assert.Equal("datos_invalidos", cuerpo.GetProperty("codigo").GetString());
        Assert.Equal(
            "Idempotency-Key",
            cuerpo.GetProperty("detalle").GetProperty("campos")[0].GetString()
        );
    }

    [Fact]
    public async Task ErrorDeValidacion_NoSeGuardaYElReintentoSeEjecuta()
    {
        var clave = Guid.NewGuid().ToString();

        var respuesta = await EnviarAsync(clave, new { otro = 1 });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var guardadas = await fabrica.ConBaseAsync(db =>
            db.ClavesIdempotencia.CountAsync(c => c.Clave == Guid.Parse(clave))
        );
        Assert.Equal(0, guardadas);
    }

    [Fact]
    public async Task Multipart_ConOtroSeparador_EsLaMismaOperacion()
    {
        var clave = Guid.NewGuid().ToString();

        async Task<HttpResponseMessage> EnviarFormularioAsync(string separador)
        {
            var formulario = new MultipartFormDataContent(separador)
            {
                { new StringContent("hola"), "texto" },
                { new ByteArrayContent([1, 2, 3]), "archivo", "a.jpg" },
            };
            var peticion = new HttpRequestMessage(HttpMethod.Post, "/api/pruebas/eco/formulario")
            {
                Content = formulario,
            };
            peticion.Headers.Add("Idempotency-Key", clave);
            return await cliente.SendAsync(peticion);
        }

        var primera = await EnviarFormularioAsync("separador-uno");
        var segunda = await EnviarFormularioAsync("separador-dos");

        Assert.Equal(HttpStatusCode.Created, primera.StatusCode);
        Assert.Equal(HttpStatusCode.Created, segunda.StatusCode);
        Assert.Equal(
            (await LeerAsync(primera)).GetProperty("id").GetString(),
            (await LeerAsync(segunda)).GetProperty("id").GetString()
        );
    }
}
