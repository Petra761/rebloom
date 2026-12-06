using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using Rebloom.Api.Models;
using Rebloom.Api.Services.Lotes;

namespace Rebloom.Tests.BaseDatos;

[Collection(ColeccionBaseDatos.Nombre)]
public class LotesTests(ContenedorPostgres postgres) : IAsyncLifetime
{
    private const decimal LatCerca = -17.7833m;
    private const decimal LngCerca = -63.1821m;

    private readonly FabricaConBase fabrica = new(postgres.CadenaPara("lotes"));
    private Usuario generador = null!;
    private Usuario reciclador = null!;

    public async Task InitializeAsync()
    {
        await fabrica.MigrarAsync();
        generador = await CrearGeneradorConNegocioAsync();
        reciclador = await fabrica.CrearUsuarioAsync(RolUsuario.Recycler);
    }

    public Task DisposeAsync() => fabrica.DisposeAsync().AsTask();

    [Fact]
    public async Task CrearManual_GuardaLoteConUbicacionExactaAparteEHistorial()
    {
        var id = Guid.NewGuid();

        var respuesta = await PublicarAsync(generador, await CuerpoAsync(id, generador));

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var dto = await LeerAsync(respuesta);
        Assert.Equal(id, dto.GetProperty("id").GetGuid());
        Assert.Equal("PUBLISHED", dto.GetProperty("estado").GetString());
        Assert.Equal(1, dto.GetProperty("version").GetInt32());
        Assert.Equal("BOX", dto.GetProperty("cantidad").GetProperty("unidad").GetString());
        var aprox = dto.GetProperty("ubicacionAproximada");
        Assert.Equal(
            UbicacionAproximada.Redondear(LatCerca),
            aprox.GetProperty("lat").GetDecimal()
        );
        Assert.Equal(300, aprox.GetProperty("radioMetros").GetInt32());
        Assert.Equal(LatCerca, dto.GetProperty("ubicacionExacta").GetProperty("lat").GetDecimal());

        var (lote, historial) = await fabrica.ConBaseAsync(async db =>
            (
                await db.Lotes.Include(l => l.Ubicacion).SingleAsync(l => l.Id == id),
                await db.HistorialEstadosLote.Where(h => h.LoteId == id).ToListAsync()
            )
        );
        Assert.Equal(MetodoPublicacion.SinIa, lote.MetodoPublicacion);
        Assert.Equal(LatCerca, lote.Ubicacion!.Latitud);
        Assert.NotEqual(lote.Ubicacion.Latitud, lote.LatitudAprox);
        var fila = Assert.Single(historial);
        Assert.Null(fila.EstadoAnterior);
        Assert.Equal(EstadoLote.Published, fila.EstadoNuevo);
        Assert.Equal(generador.Id, fila.CambiadoPor);
    }

    [Fact]
    public async Task CrearConClasificacionCorregida_MarcaLaDecisionYElMetodoConIa()
    {
        var id = Guid.NewGuid();
        var fotoId = await CrearFotoAsync(generador);
        var clasificacionId = await CrearClasificacionAsync(generador, fotoId, "PET");

        var respuesta = await PublicarAsync(
            generador,
            Cuerpo(id, fotoId, material: "CARDBOARD", clasificacionId: clasificacionId)
        );

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var dto = await LeerAsync(respuesta);
        Assert.Equal("PET", dto.GetProperty("clasificacion").GetProperty("material").GetString());
        var (lote, clasificacion) = await fabrica.ConBaseAsync(async db =>
            (
                await db.Lotes.SingleAsync(l => l.Id == id),
                await db.ClasificacionesIa.SingleAsync(c => c.Id == clasificacionId)
            )
        );
        Assert.Equal(MetodoPublicacion.ConIa, lote.MetodoPublicacion);
        Assert.Equal("Dóblalas", lote.RecomendacionPreparacion);
        Assert.Equal(DecisionHumana.Corregida, clasificacion.Decision);
        Assert.Equal("CARDBOARD", clasificacion.MaterialConfirmado);
        Assert.Equal(generador.Id, clasificacion.DecididoPor);

        // La misma clasificación no se puede usar en otro lote.
        var otro = await PublicarAsync(
            generador,
            Cuerpo(Guid.NewGuid(), fotoId, clasificacionId: clasificacionId)
        );
        Assert.Equal(HttpStatusCode.BadRequest, otro.StatusCode);
        Assert.Equal("datos_invalidos", await CodigoAsync(otro));
    }

    [Fact]
    public async Task RepetirElMismoId_DevuelveElMismoLote_YDeOtroUsuarioDa409()
    {
        var id = Guid.NewGuid();
        var cuerpo = await CuerpoAsync(id, generador);

        var primera = await PublicarAsync(generador, cuerpo);
        var segunda = await PublicarAsync(generador, cuerpo); // otra Idempotency-Key

        Assert.Equal(HttpStatusCode.Created, primera.StatusCode);
        Assert.Equal(HttpStatusCode.Created, segunda.StatusCode);
        Assert.Equal(id, (await LeerAsync(segunda)).GetProperty("id").GetGuid());
        Assert.Equal(1, await fabrica.ConBaseAsync(db => db.Lotes.CountAsync(l => l.Id == id)));

        var otroGenerador = await CrearGeneradorConNegocioAsync();
        var ajena = await PublicarAsync(otroGenerador, await CuerpoAsync(id, otroGenerador));
        Assert.Equal(HttpStatusCode.Conflict, ajena.StatusCode);
        Assert.Equal("clave_en_uso", await CodigoAsync(ajena));
    }

    [Fact]
    public async Task MismaIdempotencyKey_DevuelveLaRespuestaGuardadaSinRepetir()
    {
        var id = Guid.NewGuid();
        var clave = Guid.NewGuid();
        var cuerpo = await CuerpoAsync(id, generador);

        var primera = await PublicarAsync(generador, cuerpo, clave);
        var segunda = await PublicarAsync(generador, cuerpo, clave);

        Assert.Equal(HttpStatusCode.Created, primera.StatusCode);
        Assert.Equal(HttpStatusCode.Created, segunda.StatusCode);
        // La respuesta guardada pasa por jsonb: mismo JSON, aunque cambien espacios y orden.
        Assert.True(
            JsonNode.DeepEquals(
                JsonNode.Parse(await primera.Content.ReadAsStringAsync()),
                JsonNode.Parse(await segunda.Content.ReadAsStringAsync())
            )
        );
        Assert.Equal(
            1,
            await fabrica.ConBaseAsync(db =>
                db.HistorialEstadosLote.CountAsync(h => h.LoteId == id)
            )
        );
    }

    [Fact]
    public async Task FotoAjena_Da404()
    {
        var otroGenerador = await CrearGeneradorConNegocioAsync();
        var fotoAjena = await CrearFotoAsync(otroGenerador);

        var respuesta = await PublicarAsync(generador, Cuerpo(Guid.NewGuid(), fotoAjena));

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        Assert.Equal("no_encontrado", await CodigoAsync(respuesta));
    }

    [Fact]
    public async Task MaterialYUnidadInvalidos_Da400ConLosCampos()
    {
        var fotoId = await CrearFotoAsync(generador);

        var respuesta = await PublicarAsync(
            generador,
            Cuerpo(Guid.NewGuid(), fotoId, material: "ORO", unidad: "LITRO")
        );

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var campos = (await LeerAsync(respuesta))
            .GetProperty("detalle")
            .GetProperty("campos")
            .EnumerateArray()
            .Select(c => c.GetString())
            .ToList();
        Assert.Contains("material", campos);
        Assert.Contains("cantidad.unidad", campos);
    }

    [Fact]
    public async Task Listado_FiltraPorRadioYNuncaTraeLaUbicacionExacta()
    {
        var cerca = Guid.NewGuid();
        var lejos = Guid.NewGuid();
        await PublicarAsync(generador, await CuerpoAsync(cerca, generador));
        await PublicarAsync(
            generador,
            await CuerpoAsync(lejos, generador, lat: -17.95m, lng: -63.35m)
        );

        var respuesta = await GetAsync(
            reciclador,
            FormattableString.Invariant($"/api/lotes?lat={LatCerca}&lng={LngCerca}&radioKm=5")
        );

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var lista = (await LeerAsync(respuesta)).EnumerateArray().ToList();
        var item = Assert.Single(lista, l => l.GetProperty("id").GetGuid() == cerca);
        Assert.DoesNotContain(lista, l => l.GetProperty("id").GetGuid() == lejos);
        Assert.False(item.TryGetProperty("ubicacionExacta", out _));
        Assert.NotEqual(
            LatCerca,
            item.GetProperty("ubicacionAproximada").GetProperty("lat").GetDecimal()
        );
        Assert.True(item.GetProperty("distanciaKm").GetDouble() < 0.5);

        var sinCentro = (await LeerAsync(await GetAsync(reciclador, "/api/lotes")))
            .EnumerateArray()
            .Single(l => l.GetProperty("id").GetGuid() == lejos);
        Assert.Equal(JsonValueKind.Null, sinCentro.GetProperty("distanciaKm").ValueKind);
    }

    [Fact]
    public async Task Listado_ConLatSinLng_Da400()
    {
        var respuesta = await GetAsync(reciclador, "/api/lotes?lat=-17.78");

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Equal("datos_invalidos", await CodigoAsync(respuesta));
    }

    [Fact]
    public async Task Detalle_SoloElDuenoVeLaUbicacionExactaYLaClasificacion()
    {
        var id = Guid.NewGuid();
        var fotoId = await CrearFotoAsync(generador);
        var clasificacionId = await CrearClasificacionAsync(generador, fotoId, "CARDBOARD");
        await PublicarAsync(generador, Cuerpo(id, fotoId, clasificacionId: clasificacionId));

        var delDueno = await LeerAsync(await GetAsync(generador, $"/api/lotes/{id}"));
        var delReciclador = await LeerAsync(await GetAsync(reciclador, $"/api/lotes/{id}"));
        var otroGenerador = await CrearGeneradorConNegocioAsync();
        var ajeno = await GetAsync(otroGenerador, $"/api/lotes/{id}");

        Assert.Equal(JsonValueKind.Object, delDueno.GetProperty("ubicacionExacta").ValueKind);
        Assert.Equal(JsonValueKind.Object, delDueno.GetProperty("clasificacion").ValueKind);
        Assert.Equal(JsonValueKind.Null, delReciclador.GetProperty("ubicacionExacta").ValueKind);
        Assert.Equal(JsonValueKind.Null, delReciclador.GetProperty("clasificacion").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, ajeno.StatusCode);
    }

    [Fact]
    public async Task Cierre_DesdePublished_CierraYRepetirloDa409()
    {
        var id = Guid.NewGuid();
        await PublicarAsync(generador, await CuerpoAsync(id, generador));

        var respuesta = await CerrarAsync(generador, id);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var dto = await LeerAsync(respuesta);
        Assert.Equal("CLOSED", dto.GetProperty("estado").GetString());
        Assert.Equal(2, dto.GetProperty("version").GetInt32());
        var historial = await fabrica.ConBaseAsync(db =>
            db.HistorialEstadosLote.Where(h => h.LoteId == id).OrderBy(h => h.Id).ToListAsync()
        );
        Assert.Equal(2, historial.Count);
        Assert.Equal(EstadoLote.Published, historial[1].EstadoAnterior);
        Assert.Equal(EstadoLote.Closed, historial[1].EstadoNuevo);

        var repetido = await CerrarAsync(generador, id);
        Assert.Equal(HttpStatusCode.Conflict, repetido.StatusCode);
        Assert.Equal("CLOSED", await EstadoActualAsync(repetido));
    }

    [Fact]
    public async Task Cierre_DeUnLoteReservado_Da409ConEstadoActual()
    {
        var id = Guid.NewGuid();
        await PublicarAsync(generador, await CuerpoAsync(id, generador));
        await ReservarAMano(id, reciclador, DateTime.UtcNow.AddMinutes(-5), minutos: 30);

        var respuesta = await CerrarAsync(generador, id);

        Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
        var problema = await LeerAsync(respuesta);
        Assert.Equal("transicion_invalida", problema.GetProperty("codigo").GetString());
        Assert.Equal(
            "RESERVED",
            problema.GetProperty("detalle").GetProperty("estadoActual").GetString()
        );
    }

    [Fact]
    public async Task ReservaVencida_SeLiberaAlLeerElLote()
    {
        var id = Guid.NewGuid();
        await PublicarAsync(generador, await CuerpoAsync(id, generador));
        await ReservarAMano(id, reciclador, DateTime.UtcNow.AddMinutes(-40), minutos: 30);

        var dto = await LeerAsync(await GetAsync(generador, $"/api/lotes/{id}"));

        Assert.Equal("PUBLISHED", dto.GetProperty("estado").GetString());
        Assert.Equal(JsonValueKind.Null, dto.GetProperty("reserva").ValueKind);
        var (reserva, ultima) = await fabrica.ConBaseAsync(async db =>
            (
                await db.Reservas.SingleAsync(r => r.LoteId == id),
                await db
                    .HistorialEstadosLote.Where(h => h.LoteId == id)
                    .OrderByDescending(h => h.Id)
                    .FirstAsync()
            )
        );
        Assert.Equal(EstadoReserva.Expired, reserva.Estado);
        Assert.NotNull(reserva.FinalizadaEn);
        Assert.Equal(OrigenCambio.Sistema, ultima.Origen);
        Assert.Null(ultima.CambiadoPor);
        Assert.Equal(EstadoLote.Published, ultima.EstadoNuevo);
    }

    [Fact]
    public async Task ReservaVigente_ElRecicladorVeUbicacionExactaYSusLotes()
    {
        var id = Guid.NewGuid();
        await PublicarAsync(generador, await CuerpoAsync(id, generador));
        await ReservarAMano(id, reciclador, DateTime.UtcNow, minutos: 30);

        var detalle = await LeerAsync(await GetAsync(reciclador, $"/api/lotes/{id}"));
        var mios = (await LeerAsync(await GetAsync(reciclador, "/api/lotes/mios")))
            .EnumerateArray()
            .Select(l => l.GetProperty("id").GetGuid());
        var otroReciclador = await fabrica.CrearUsuarioAsync(RolUsuario.Recycler);
        var ajeno = await GetAsync(otroReciclador, $"/api/lotes/{id}");

        Assert.Equal(
            LatCerca,
            detalle.GetProperty("ubicacionExacta").GetProperty("lat").GetDecimal()
        );
        Assert.Equal("CONFIRMED", detalle.GetProperty("reserva").GetProperty("estado").GetString());
        Assert.Contains(id, mios);
        Assert.Equal(HttpStatusCode.NotFound, ajeno.StatusCode);
    }

    [Fact]
    public async Task ValorEstimado_UsaElMejorPrecioVigenteYEsNullSinKg()
    {
        await CrearPrecioAsync("PET", 1.50m);
        await CrearPrecioAsync("PET", 1.20m);
        var conKg = Guid.NewGuid();
        var sinKg = Guid.NewGuid();
        var fotoA = await CrearFotoAsync(generador);
        var fotoB = await CrearFotoAsync(generador);

        var a = await LeerAsync(
            await PublicarAsync(generador, Cuerpo(conKg, fotoA, material: "PET", kg: 10m))
        );
        var b = await LeerAsync(
            await PublicarAsync(generador, Cuerpo(sinKg, fotoB, material: "PET"))
        );

        var valor = a.GetProperty("valorEstimado");
        Assert.Equal(15.00m, valor.GetProperty("montoBs").GetDecimal());
        Assert.Equal(1.50m, valor.GetProperty("precioPorKg").GetDecimal());
        Assert.True(valor.GetProperty("esDemo").GetBoolean());
        Assert.Equal(JsonValueKind.Null, b.GetProperty("valorEstimado").ValueKind);

        var mios = (await LeerAsync(await GetAsync(generador, "/api/lotes/mios")))
            .EnumerateArray()
            .Select(l => l.GetProperty("id").GetGuid());
        Assert.Contains(conKg, mios);
        Assert.Contains(sinKg, mios);
    }

    // ---- Ayudas ----

    private async Task<Usuario> CrearGeneradorConNegocioAsync()
    {
        var usuario = await fabrica.CrearUsuarioAsync(RolUsuario.Generator);
        await CrearOrganizacionAsync(usuario, TipoOrganizacion.Negocio);
        return usuario;
    }

    private async Task<Guid> CrearOrganizacionAsync(Usuario responsable, TipoOrganizacion tipo)
    {
        var organizacion = new Organizacion
        {
            Id = Guid.NewGuid(),
            Tipo = tipo,
            Nombre = "Organización de prueba",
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

    private async Task CrearPrecioAsync(string material, decimal precio)
    {
        var responsable = await fabrica.CrearUsuarioAsync(RolUsuario.CollectionCenter);
        var centroId = await CrearOrganizacionAsync(responsable, TipoOrganizacion.CentroAcopio);
        await fabrica.ConBaseAsync(db =>
        {
            db.PreciosCentro.Add(
                new PrecioCentro
                {
                    CentroId = centroId,
                    MaterialCodigo = material,
                    PrecioPorKg = precio,
                    CalidadRequerida = "Limpio",
                    Fuente = "Prueba",
                    PublicadoPor = responsable.Id,
                    EsDatoPrueba = true,
                }
            );
            return db.SaveChangesAsync();
        });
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

    private async Task<Guid> CrearClasificacionAsync(Usuario dueno, Guid fotoId, string material)
    {
        var clasificacion = new ClasificacionIa
        {
            Id = Guid.NewGuid(),
            SolicitadoPor = dueno.Id,
            FotoId = fotoId,
            TipoEntrada = TipoEntradaIa.Foto,
            IdiomaSolicitud = Idioma.Es,
            Resultado = ResultadoIa.Ok,
            MaterialPropuesto = material,
            Contaminacion = Contaminacion.None,
            Recomendacion = "Dóblalas",
            ProveedorModelo = "prueba/modelo",
        };
        await fabrica.ConBaseAsync(db =>
        {
            db.ClasificacionesIa.Add(clasificacion);
            return db.SaveChangesAsync();
        });
        return clasificacion.Id;
    }

    /// <summary>Simula lo que hará la parte 5: reserva CONFIRMED y lote RESERVED.</summary>
    private Task<int> ReservarAMano(Guid loteId, Usuario quien, DateTime desde, int minutos) =>
        fabrica.ConBaseAsync(async db =>
        {
            var lote = await db.Lotes.SingleAsync(l => l.Id == loteId);
            lote.Estado = EstadoLote.Reserved;
            lote.Version++;
            db.Reservas.Add(
                new Reserva
                {
                    LoteId = loteId,
                    RecicladorId = quien.Id,
                    ConfirmadaEn = desde,
                    ExpiraEn = desde.AddMinutes(minutos),
                }
            );
            return await db.SaveChangesAsync();
        });

    private async Task<object> CuerpoAsync(
        Guid id,
        Usuario dueno,
        decimal lat = LatCerca,
        decimal lng = LngCerca
    ) => Cuerpo(id, await CrearFotoAsync(dueno), lat: lat, lng: lng);

    private static object Cuerpo(
        Guid id,
        Guid fotoId,
        string material = "CARDBOARD",
        string unidad = "BOX",
        Guid? clasificacionId = null,
        decimal? kg = null,
        decimal lat = LatCerca,
        decimal lng = LngCerca
    ) =>
        new
        {
            id,
            fotoId,
            clasificacionId,
            material,
            contaminacion = "NONE",
            descripcion = "8 cajas grandes",
            cantidad = new { valor = 8, unidad },
            kgDeclarados = kg,
            ubicacion = new { lat, lng },
        };

    private Task<HttpResponseMessage> PublicarAsync(
        Usuario usuario,
        object cuerpo,
        Guid? clave = null
    ) => EnviarAsync(usuario, HttpMethod.Post, "/api/lotes", cuerpo, clave);

    private Task<HttpResponseMessage> CerrarAsync(Usuario usuario, Guid id) =>
        EnviarAsync(usuario, HttpMethod.Post, $"/api/lotes/{id}/cierre", null);

    private Task<HttpResponseMessage> GetAsync(Usuario usuario, string ruta) =>
        EnviarAsync(usuario, HttpMethod.Get, ruta, null);

    private Task<HttpResponseMessage> EnviarAsync(
        Usuario usuario,
        HttpMethod metodo,
        string ruta,
        object? cuerpo,
        Guid? clave = null
    )
    {
        var peticion = new HttpRequestMessage(metodo, ruta);
        if (cuerpo is not null)
        {
            peticion.Content = JsonContent.Create(cuerpo);
        }
        peticion.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            FabricaConBase.TokenPara(usuario)
        );
        if (metodo == HttpMethod.Post)
        {
            peticion.Headers.Add("Idempotency-Key", (clave ?? Guid.NewGuid()).ToString());
        }
        return fabrica.CreateClient().SendAsync(peticion);
    }

    private static async Task<JsonElement> LeerAsync(HttpResponseMessage respuesta) =>
        await respuesta.Content.ReadFromJsonAsync<JsonElement>();

    private static async Task<string> CodigoAsync(HttpResponseMessage respuesta) =>
        (await LeerAsync(respuesta)).GetProperty("codigo").GetString()!;

    private static async Task<string> EstadoActualAsync(HttpResponseMessage respuesta) =>
        (await LeerAsync(respuesta))
            .GetProperty("detalle")
            .GetProperty("estadoActual")
            .GetString()!;
}
