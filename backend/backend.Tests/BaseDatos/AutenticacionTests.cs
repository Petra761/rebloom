using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Rebloom.Api.Models;

namespace Rebloom.Tests.BaseDatos;

[Collection(ColeccionBaseDatos.Nombre)]
public class AutenticacionTests(ContenedorPostgres postgres) : IAsyncLifetime
{
    private const string Contrasena = "una-contrasena-segura";

    private readonly FabricaConBase fabrica = new(postgres.CadenaPara("autenticacion"));
    private HttpClient cliente = null!;

    public async Task InitializeAsync()
    {
        await fabrica.MigrarAsync();
        cliente = fabrica.CreateClient();
    }

    public Task DisposeAsync()
    {
        cliente.Dispose();
        return fabrica.DisposeAsync().AsTask();
    }

    private static string EmailNuevo() => $"{Guid.NewGuid():N}@pruebas.bo";

    private Task<HttpResponseMessage> RegistrarAsync(object cuerpo) =>
        cliente.PostAsJsonAsync("/api/auth/registro", cuerpo);

    private static async Task<JsonElement> LeerAsync(HttpResponseMessage respuesta) =>
        await respuesta.Content.ReadFromJsonAsync<JsonElement>();

    private static string Codigo(JsonElement problema) =>
        problema.GetProperty("codigo").GetString()!;

    private async Task<HttpResponseMessage> YoAsync(string? token)
    {
        var peticion = new HttpRequestMessage(HttpMethod.Get, "/api/auth/yo");
        if (token is not null)
        {
            peticion.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        return await cliente.SendAsync(peticion);
    }

    [Fact]
    public async Task Registro_DevuelveSesionYElTokenSirveParaYo()
    {
        var email = EmailNuevo();

        var respuesta = await RegistrarAsync(
            new
            {
                nombre = "Tienda Don Pepe",
                email,
                contrasena = Contrasena,
                rol = "GENERATOR",
                idioma = "en",
            }
        );

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var sesion = await LeerAsync(respuesta);
        var usuario = sesion.GetProperty("usuario");
        Assert.Equal("GENERATOR", usuario.GetProperty("rol").GetString());
        Assert.Equal("en", usuario.GetProperty("idioma").GetString());
        Assert.Equal(JsonValueKind.Null, usuario.GetProperty("centroId").ValueKind);
        Assert.True(sesion.GetProperty("expiraEn").GetDateTime() > DateTime.UtcNow);

        var yo = await YoAsync(sesion.GetProperty("token").GetString());
        Assert.Equal(HttpStatusCode.OK, yo.StatusCode);
        var datos = await LeerAsync(yo);
        Assert.Equal(usuario.GetProperty("id").GetGuid(), datos.GetProperty("id").GetGuid());
        Assert.Equal("Tienda Don Pepe", datos.GetProperty("nombre").GetString());

        // El negocio queda con su organización y la membresía responsable.
        var id = usuario.GetProperty("id").GetGuid();
        var miembro = await fabrica.ConBaseAsync(db =>
            db.MiembrosOrganizacion.Include(m => m.Organizacion).SingleAsync(m => m.UsuarioId == id)
        );
        Assert.True(miembro.EsResponsable);
        Assert.Equal(TipoOrganizacion.Negocio, miembro.Organizacion!.Tipo);
    }

    [Fact]
    public async Task RegistroDeCentro_DevuelveCentroIdYResuelveLaZonaPorNombre()
    {
        var zona = new Zona
        {
            Nombre = $"Zona {Guid.NewGuid():N}",
            Municipio = "Santa Cruz de la Sierra",
            Departamento = "Santa Cruz",
        };
        await fabrica.ConBaseAsync(db =>
        {
            db.Zonas.Add(zona);
            return db.SaveChangesAsync();
        });

        var respuesta = await RegistrarAsync(
            new
            {
                nombre = "Encargado Acopio",
                email = EmailNuevo(),
                contrasena = Contrasena,
                rol = "COLLECTION_CENTER",
                idioma = "es",
                centro = new
                {
                    nombre = "Acopio Norte",
                    zona = zona.Nombre.ToUpperInvariant(),
                    ubicacion = new { lat = -17.76, lng = -63.19 },
                },
            }
        );

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var usuario = (await LeerAsync(respuesta)).GetProperty("usuario");
        var centroId = usuario.GetProperty("centroId").GetGuid();
        var centro = await fabrica.ConBaseAsync(db =>
            db.Organizaciones.SingleAsync(o => o.Id == centroId)
        );
        Assert.Equal(TipoOrganizacion.CentroAcopio, centro.Tipo);
        Assert.Equal("Acopio Norte", centro.Nombre);
        Assert.Equal(zona.Id, centro.ZonaId);
        Assert.Equal(-17.76m, centro.Latitud);
    }

    [Fact]
    public async Task RegistroDeCentroSinDatosDelCentro_Devuelve400()
    {
        var respuesta = await RegistrarAsync(
            new
            {
                nombre = "Acopio",
                email = EmailNuevo(),
                contrasena = Contrasena,
                rol = "COLLECTION_CENTER",
                idioma = "es",
            }
        );

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Equal("datos_invalidos", Codigo(await LeerAsync(respuesta)));
    }

    [Fact]
    public async Task EmailRepetidoConOtrasMayusculas_Devuelve409()
    {
        var email = EmailNuevo();
        var cuerpo = new
        {
            nombre = "Reciclador",
            email,
            contrasena = Contrasena,
            rol = "RECYCLER",
            idioma = "es",
        };
        await RegistrarAsync(cuerpo);

        var respuesta = await RegistrarAsync(cuerpo with { email = email.ToUpperInvariant() });

        Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
        Assert.Equal("email_en_uso", Codigo(await LeerAsync(respuesta)));
    }

    [Fact]
    public async Task RegistroComoAdmin_Devuelve400()
    {
        var respuesta = await RegistrarAsync(
            new
            {
                nombre = "Intruso",
                email = EmailNuevo(),
                contrasena = Contrasena,
                rol = "ADMIN",
                idioma = "es",
            }
        );

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var problema = await LeerAsync(respuesta);
        Assert.Equal("datos_invalidos", Codigo(problema));
        Assert.Contains(
            "rol",
            problema
                .GetProperty("detalle")
                .GetProperty("campos")
                .EnumerateArray()
                .Select(c => c.GetString())
        );
    }

    [Fact]
    public async Task Login_CorrectoDevuelveSesionEIncorrectoDevuelve401()
    {
        var email = EmailNuevo();
        await RegistrarAsync(
            new
            {
                nombre = "Reciclador",
                email,
                contrasena = Contrasena,
                rol = "RECYCLER",
                idioma = "es",
            }
        );

        var correcto = await cliente.PostAsJsonAsync(
            "/api/auth/login",
            new { email = email.ToUpperInvariant(), contrasena = Contrasena }
        );
        var incorrecto = await cliente.PostAsJsonAsync(
            "/api/auth/login",
            new { email, contrasena = "otra-contrasena" }
        );
        var inexistente = await cliente.PostAsJsonAsync(
            "/api/auth/login",
            new { email = EmailNuevo(), contrasena = Contrasena }
        );

        Assert.Equal(HttpStatusCode.OK, correcto.StatusCode);
        Assert.Equal(
            "RECYCLER",
            (await LeerAsync(correcto)).GetProperty("usuario").GetProperty("rol").GetString()
        );
        Assert.Equal(HttpStatusCode.Unauthorized, incorrecto.StatusCode);
        Assert.Equal("credenciales_invalidas", Codigo(await LeerAsync(incorrecto)));
        Assert.Equal(HttpStatusCode.Unauthorized, inexistente.StatusCode);
        Assert.Equal("credenciales_invalidas", Codigo(await LeerAsync(inexistente)));
    }

    [Fact]
    public async Task YoSinToken_Devuelve401()
    {
        var respuesta = await YoAsync(null);

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal("no_autenticado", Codigo(await LeerAsync(respuesta)));
    }
}
