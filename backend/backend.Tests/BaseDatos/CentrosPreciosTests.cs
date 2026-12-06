using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Rebloom.Api.Models;

namespace Rebloom.Tests.BaseDatos;

[Collection(ColeccionBaseDatos.Nombre)]
public class CentrosPreciosTests(ContenedorPostgres postgres) : IAsyncLifetime
{
    private readonly FabricaConBase fabrica = new(postgres.CadenaPara("centros_precios"));
    private ApiDePrueba api = null!;
    private Usuario encargado = null!;
    private Guid centroId;

    public async Task InitializeAsync()
    {
        await fabrica.MigrarAsync();
        api = new ApiDePrueba(fabrica);
        encargado = await fabrica.CrearUsuarioAsync(RolUsuario.CollectionCenter);
        centroId = await api.CrearOrganizacionAsync(
            encargado,
            TipoOrganizacion.CentroAcopio,
            "Acopio Norte",
            esDemo: true
        );
    }

    public Task DisposeAsync() => fabrica.DisposeAsync().AsTask();

    [Fact]
    public async Task ActualizarPrecio_CierraElAnteriorYDejaUnSoloVigente()
    {
        var primera = await ActualizarAsync(encargado, "PET", 1.20m);
        var segunda = await ActualizarAsync(encargado, "PET", 1.50m);

        Assert.Equal(HttpStatusCode.OK, primera.StatusCode);
        Assert.Equal(HttpStatusCode.OK, segunda.StatusCode);
        var dto = await ApiDePrueba.LeerAsync(segunda);
        Assert.Equal(1.50m, dto.GetProperty("precioPorKg").GetDecimal());
        Assert.Equal("Acopio Norte", dto.GetProperty("centroNombre").GetString());
        Assert.True(dto.GetProperty("esDemo").GetBoolean());

        var filas = await fabrica.ConBaseAsync(db =>
            db.PreciosCentro.Where(p => p.CentroId == centroId && p.MaterialCodigo == "PET")
                .OrderBy(p => p.Id)
                .ToListAsync()
        );
        Assert.Equal(2, filas.Count);
        Assert.NotNull(filas[0].VigenteHasta);
        Assert.Null(filas[1].VigenteHasta);
    }

    [Fact]
    public async Task ActualizarPrecioDeUnMaterialNoComerciable_Da400()
    {
        var respuesta = await ActualizarAsync(encargado, "CONTAMINATED", 1m);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var campos = (await ApiDePrueba.LeerAsync(respuesta))
            .GetProperty("detalle")
            .GetProperty("campos")
            .EnumerateArray()
            .Select(c => c.GetString());
        Assert.Contains("material", campos);
    }

    [Fact]
    public async Task UnRecicladorNoPuedeActualizarPrecios()
    {
        var reciclador = await fabrica.CrearUsuarioAsync(RolUsuario.Recycler);

        var respuesta = await ActualizarAsync(reciclador, "PET", 1m);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    [Fact]
    public async Task ListarPrecios_OrdenaDeMayorAMenorYFiltraPorMaterial()
    {
        var otroEncargado = await fabrica.CrearUsuarioAsync(RolUsuario.CollectionCenter);
        await api.CrearOrganizacionAsync(otroEncargado, TipoOrganizacion.CentroAcopio);
        await ActualizarAsync(encargado, "CARDBOARD", 0.60m);
        await ActualizarAsync(otroEncargado, "CARDBOARD", 0.90m);
        await ActualizarAsync(otroEncargado, "MIXED", 5m);

        var respuesta = await api.GetAsync(encargado, "/api/precios?material=CARDBOARD");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var lista = (await ApiDePrueba.LeerAsync(respuesta)).EnumerateArray().ToList();
        Assert.All(lista, p => Assert.Equal("CARDBOARD", p.GetProperty("material").GetString()));
        var precios = lista.Select(p => p.GetProperty("precioPorKg").GetDecimal()).ToList();
        Assert.Equal(precios.OrderByDescending(p => p), precios);
        Assert.Equal(0.90m, precios[0]);
    }

    [Fact]
    public async Task ListarPreciosConMaterialInexistente_Da400()
    {
        var respuesta = await api.GetAsync(encargado, "/api/precios?material=ORO");

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task ListarCentros_IncluyeZonaUbicacionYEsDemo()
    {
        await fabrica.ConBaseAsync(async db =>
        {
            var zona = new Zona
            {
                Nombre = "Zona de prueba",
                Municipio = "Santa Cruz de la Sierra",
                Departamento = "Santa Cruz",
            };
            db.Zonas.Add(zona);
            await db.SaveChangesAsync();
            var centro = await db.Organizaciones.SingleAsync(o => o.Id == centroId);
            centro.ZonaId = zona.Id;
            centro.Latitud = -17.76m;
            centro.Longitud = -63.19m;
            return await db.SaveChangesAsync();
        });

        var lista = (await ApiDePrueba.LeerAsync(await api.GetAsync(encargado, "/api/centros")))
            .EnumerateArray()
            .ToList();

        var centro = Assert.Single(lista, c => c.GetProperty("id").GetGuid() == centroId);
        Assert.Equal("Acopio Norte", centro.GetProperty("nombre").GetString());
        Assert.Equal("Zona de prueba", centro.GetProperty("zona").GetString());
        Assert.Equal(-17.76m, centro.GetProperty("ubicacion").GetProperty("lat").GetDecimal());
        Assert.False(centro.GetProperty("verificado").GetBoolean());
        Assert.True(centro.GetProperty("esDemo").GetBoolean());
        Assert.DoesNotContain(lista, c =>
            c.GetProperty("nombre").GetString() == "Negocio de prueba"
        );
    }

    [Fact]
    public async Task EntregasDeMiCentro_SoloTraeLosDeliveredHaciaMiCentro()
    {
        var generador = await fabrica.CrearUsuarioAsync(RolUsuario.Generator);
        await api.CrearOrganizacionAsync(generador, TipoOrganizacion.Negocio, "Negocio de prueba");
        var reciclador = await fabrica.CrearUsuarioAsync(RolUsuario.Recycler);
        var otroEncargado = await fabrica.CrearUsuarioAsync(RolUsuario.CollectionCenter);
        var otroCentro = await api.CrearOrganizacionAsync(
            otroEncargado,
            TipoOrganizacion.CentroAcopio
        );

        var mio = await api.HastaEntregaAsync(generador, reciclador, centroId);
        var recibido = await api.HastaEntregaAsync(generador, reciclador, centroId);
        await api.PostAsync(
            encargado,
            $"/api/lotes/{recibido}/recepcion",
            new { kgRecibidos = 5m, kgAceptados = 5m }
        );
        var deOtro = await api.HastaEntregaAsync(generador, reciclador, otroCentro);

        var respuesta = await api.GetAsync(encargado, "/api/centros/mio/entregas");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var ids = (await ApiDePrueba.LeerAsync(respuesta))
            .EnumerateArray()
            .Select(l => l.GetProperty("id").GetGuid())
            .ToList();
        Assert.Contains(mio, ids);
        Assert.DoesNotContain(recibido, ids);
        Assert.DoesNotContain(deOtro, ids);
    }

    private Task<HttpResponseMessage> ActualizarAsync(
        Usuario usuario,
        string material,
        decimal precio
    ) =>
        api.PutAsync(
            usuario,
            $"/api/centros/mio/precios/{material}",
            new
            {
                precioPorKg = precio,
                calidadRequerida = "Limpio y seco",
                cantidadMinimaKg = 5m,
                fuente = "Cotización telefónica",
            }
        );
}
