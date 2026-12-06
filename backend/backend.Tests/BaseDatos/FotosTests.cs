using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Rebloom.Api.Models;

namespace Rebloom.Tests.BaseDatos;

[Collection(ColeccionBaseDatos.Nombre)]
public class FotosTests(ContenedorPostgres postgres) : IAsyncLifetime
{
    private readonly FabricaConBase fabrica = new(postgres.CadenaPara("fotos"));
    private HttpClient cliente = null!;
    private string tokenGenerador = null!;

    public async Task InitializeAsync()
    {
        await fabrica.MigrarAsync();
        cliente = fabrica.CreateClient();
        tokenGenerador = FabricaConBase.TokenPara(
            await fabrica.CrearUsuarioAsync(RolUsuario.Generator)
        );
    }

    public Task DisposeAsync()
    {
        cliente.Dispose();
        return fabrica.DisposeAsync().AsTask();
    }

    /// <summary>Bytes que empiezan con la firma JPEG; el servicio no decodifica la imagen.</summary>
    private static byte[] Jpeg(int largo = 1024)
    {
        var bytes = new byte[largo];
        Random.Shared.NextBytes(bytes);
        bytes[0] = 0xFF;
        bytes[1] = 0xD8;
        bytes[2] = 0xFF;
        return bytes;
    }

    private Task<HttpResponseMessage> SubirAsync(
        Guid idCliente,
        byte[]? foto,
        string? token = null,
        Guid? clave = null
    )
    {
        var formulario = new MultipartFormDataContent
        {
            { new StringContent(idCliente.ToString()), "idCliente" },
            { new StringContent("2026-12-06T18:20:00Z"), "capturadaEn" },
        };
        if (foto is not null)
        {
            var archivo = new ByteArrayContent(foto);
            archivo.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
            formulario.Add(archivo, "foto", $"{idCliente}.jpg");
        }

        var peticion = new HttpRequestMessage(HttpMethod.Post, "/api/lotes/fotos")
        {
            Content = formulario,
        };
        peticion.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            token ?? tokenGenerador
        );
        peticion.Headers.Add("Idempotency-Key", (clave ?? idCliente).ToString());
        return cliente.SendAsync(peticion);
    }

    private Task<HttpResponseMessage> VerAsync(Guid id)
    {
        var peticion = new HttpRequestMessage(HttpMethod.Get, $"/api/lotes/fotos/{id}");
        peticion.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenGenerador);
        return cliente.SendAsync(peticion);
    }

    private static async Task<JsonElement> LeerAsync(HttpResponseMessage respuesta) =>
        await respuesta.Content.ReadFromJsonAsync<JsonElement>();

    private static async Task<string> CodigoAsync(HttpResponseMessage respuesta) =>
        (await LeerAsync(respuesta)).GetProperty("codigo").GetString()!;

    [Fact]
    public async Task Subida_Devuelve201YElGetDevuelveLosMismosBytes()
    {
        var id = Guid.NewGuid();
        var foto = Jpeg();

        var subida = await SubirAsync(id, foto);

        Assert.Equal(HttpStatusCode.Created, subida.StatusCode);
        var cuerpo = await LeerAsync(subida);
        Assert.Equal(id, cuerpo.GetProperty("id").GetGuid());
        Assert.True(cuerpo.TryGetProperty("recibidaEn", out _));

        var vista = await VerAsync(id);
        Assert.Equal(HttpStatusCode.OK, vista.StatusCode);
        Assert.Equal("image/jpeg", vista.Content.Headers.ContentType?.MediaType);
        Assert.Equal(foto, await vista.Content.ReadAsByteArrayAsync());
        Assert.True(vista.Headers.CacheControl?.Private);
    }

    [Fact]
    public async Task ArchivoQueNoEsJpeg_Devuelve415()
    {
        byte[] png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00];

        var respuesta = await SubirAsync(Guid.NewGuid(), png);

        Assert.Equal(HttpStatusCode.UnsupportedMediaType, respuesta.StatusCode);
        Assert.Equal("formato_no_soportado", await CodigoAsync(respuesta));
    }

    [Fact]
    public async Task FotoDeMasDe2MB_Devuelve413()
    {
        var respuesta = await SubirAsync(Guid.NewGuid(), Jpeg(2 * 1024 * 1024 + 1));

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, respuesta.StatusCode);
        Assert.Equal("foto_muy_grande", await CodigoAsync(respuesta));
    }

    [Fact]
    public async Task FormularioSinFoto_Devuelve400FotoInvalida()
    {
        var respuesta = await SubirAsync(Guid.NewGuid(), null);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Equal("foto_invalida", await CodigoAsync(respuesta));
    }

    [Fact]
    public async Task MismaClave_DevuelveLaMismaRespuesta()
    {
        var id = Guid.NewGuid();
        var foto = Jpeg();

        var primera = await SubirAsync(id, foto);
        var segunda = await SubirAsync(id, foto);

        // La respuesta guardada sale de un jsonb: mismos valores, no necesariamente el mismo texto.
        Assert.Equal(HttpStatusCode.Created, segunda.StatusCode);
        var a = await LeerAsync(primera);
        var b = await LeerAsync(segunda);
        Assert.Equal(a.GetProperty("id").GetGuid(), b.GetProperty("id").GetGuid());
        Assert.Equal(
            a.GetProperty("recibidaEn").GetDateTime(),
            b.GetProperty("recibidaEn").GetDateTime()
        );
    }

    [Fact]
    public async Task MismoIdConOtraClave_DevuelveLoGuardadoSinDuplicar()
    {
        var id = Guid.NewGuid();
        var foto = Jpeg();

        var primera = await LeerAsync(await SubirAsync(id, foto));
        var segunda = await SubirAsync(id, foto, clave: Guid.NewGuid());

        Assert.Equal(HttpStatusCode.Created, segunda.StatusCode);
        var cuerpo = await LeerAsync(segunda);
        Assert.Equal(id, cuerpo.GetProperty("id").GetGuid());
        Assert.Equal(
            primera.GetProperty("recibidaEn").GetDateTime(),
            cuerpo.GetProperty("recibidaEn").GetDateTime()
        );
        Assert.Equal(1, await fabrica.ConBaseAsync(db => db.Fotos.CountAsync(f => f.Id == id)));
    }

    [Fact]
    public async Task MismoIdDeOtroGenerador_Devuelve409()
    {
        var id = Guid.NewGuid();
        await SubirAsync(id, Jpeg());
        var otro = FabricaConBase.TokenPara(await fabrica.CrearUsuarioAsync(RolUsuario.Generator));

        var respuesta = await SubirAsync(id, Jpeg(), otro);

        Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
        Assert.Equal("clave_en_uso", await CodigoAsync(respuesta));
    }

    [Fact]
    public async Task Reciclador_NoPuedeSubir()
    {
        var reciclador = FabricaConBase.TokenPara(
            await fabrica.CrearUsuarioAsync(RolUsuario.Recycler)
        );

        var respuesta = await SubirAsync(Guid.NewGuid(), Jpeg(), reciclador);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
        Assert.Equal("sin_permiso", await CodigoAsync(respuesta));
    }

    [Fact]
    public async Task FotoOcultaOInexistente_Devuelve404()
    {
        var id = Guid.NewGuid();
        await SubirAsync(id, Jpeg());
        await fabrica.ConBaseAsync(db =>
            db.Fotos.Where(f => f.Id == id)
                .ExecuteUpdateAsync(s => s.SetProperty(f => f.Oculta, true))
        );

        var oculta = await VerAsync(id);
        var inexistente = await VerAsync(Guid.NewGuid());

        Assert.Equal(HttpStatusCode.NotFound, oculta.StatusCode);
        Assert.Equal("no_encontrado", await CodigoAsync(oculta));
        Assert.Equal(HttpStatusCode.NotFound, inexistente.StatusCode);
    }
}
