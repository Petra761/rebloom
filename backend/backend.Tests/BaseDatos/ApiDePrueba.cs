using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Rebloom.Api.Models;

namespace Rebloom.Tests.BaseDatos;

/// <summary>
/// Ayudas para las pruebas de centros, precios e impacto: crear actores y llevar un lote
/// por la API hasta el estado que se necesite.
/// </summary>
public class ApiDePrueba(FabricaConBase fabrica)
{
    public async Task<Guid> CrearOrganizacionAsync(
        Usuario responsable,
        TipoOrganizacion tipo,
        string nombre = "Organización de prueba",
        bool esDemo = false
    )
    {
        var organizacion = new Organizacion
        {
            Id = Guid.NewGuid(),
            Tipo = tipo,
            Nombre = nombre,
            EsDatoPrueba = esDemo,
        };
        organizacion.Miembros.Add(
            new MiembroOrganizacion { UsuarioId = responsable.Id, EsResponsable = true }
        );
        await fabrica.ConBaseAsync(db =>
        {
            db.Organizaciones.Add(organizacion);
            return db.SaveChangesAsync();
        });
        return organizacion.Id;
    }

    public async Task<Guid> PublicarAsync(Usuario generador, decimal? kg = null)
    {
        var foto = new Foto
        {
            Id = Guid.NewGuid(),
            UsuarioId = generador.Id,
            Contenido = [0xFF, 0xD8, 0xFF, 0xE0],
            Bytes = 4,
            CapturadaEn = DateTime.UtcNow,
        };
        await fabrica.ConBaseAsync(db =>
        {
            db.Fotos.Add(foto);
            return db.SaveChangesAsync();
        });
        var id = Guid.NewGuid();
        var respuesta = await PostAsync(
            generador,
            "/api/lotes",
            new
            {
                id,
                fotoId = foto.Id,
                material = "CARDBOARD",
                contaminacion = "NONE",
                cantidad = new { valor = 8, unidad = "BOX" },
                kgDeclarados = kg,
                ubicacion = new { lat = -17.7833m, lng = -63.1821m },
            }
        );
        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        return id;
    }

    /// <summary>Publica, reserva, recoge y entrega; devuelve el id del lote en DELIVERED.</summary>
    public async Task<Guid> HastaEntregaAsync(
        Usuario generador,
        Usuario reciclador,
        Guid centroId,
        decimal? kgDeclarados = null,
        decimal? kgRecogidos = null
    )
    {
        var id = await PublicarAsync(generador, kgDeclarados);
        await EsperarAsync(PostAsync(reciclador, $"/api/lotes/{id}/reservas", null));
        await EsperarAsync(PostAsync(reciclador, $"/api/lotes/{id}/recogida", new { kgRecogidos }));
        await EsperarAsync(PostAsync(reciclador, $"/api/lotes/{id}/entrega", new { centroId }));
        return id;
    }

    public Task<HttpResponseMessage> PostAsync(Usuario usuario, string ruta, object? cuerpo) =>
        EnviarAsync(usuario, HttpMethod.Post, ruta, cuerpo);

    public Task<HttpResponseMessage> PutAsync(Usuario usuario, string ruta, object cuerpo) =>
        EnviarAsync(usuario, HttpMethod.Put, ruta, cuerpo);

    public Task<HttpResponseMessage> GetAsync(Usuario usuario, string ruta) =>
        EnviarAsync(usuario, HttpMethod.Get, ruta, null);

    public static async Task<JsonElement> LeerAsync(HttpResponseMessage respuesta) =>
        await respuesta.Content.ReadFromJsonAsync<JsonElement>();

    private Task<HttpResponseMessage> EnviarAsync(
        Usuario usuario,
        HttpMethod metodo,
        string ruta,
        object? cuerpo
    )
    {
        var peticion = new HttpRequestMessage(metodo, ruta);
        if (cuerpo is not null)
        {
            peticion.Content = JsonContent.Create(cuerpo);
        }
        if (metodo == HttpMethod.Post || metodo == HttpMethod.Put)
        {
            peticion.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());
        }
        peticion.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            FabricaConBase.TokenPara(usuario)
        );
        return fabrica.CreateClient().SendAsync(peticion);
    }

    private static async Task EsperarAsync(Task<HttpResponseMessage> envio)
    {
        var respuesta = await envio;
        Assert.True(
            respuesta.IsSuccessStatusCode,
            $"{respuesta.StatusCode}: {await respuesta.Content.ReadAsStringAsync()}"
        );
    }
}
