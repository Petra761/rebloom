using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Rebloom.Api.Models;

namespace Rebloom.Tests.BaseDatos;

[Collection(ColeccionBaseDatos.Nombre)]
public class OperacionLoteTests(ContenedorPostgres postgres) : IAsyncLifetime
{
    private readonly FabricaConBase fabrica = new(postgres.CadenaPara("operacion"));
    private Usuario generador = null!;
    private Usuario reciclador = null!;
    private Usuario encargado = null!;
    private Guid centroId;

    public async Task InitializeAsync()
    {
        await fabrica.MigrarAsync();
        generador = await fabrica.CrearUsuarioAsync(RolUsuario.Generator);
        await CrearOrganizacionAsync(generador, TipoOrganizacion.Negocio);
        reciclador = await fabrica.CrearUsuarioAsync(RolUsuario.Recycler);
        encargado = await fabrica.CrearUsuarioAsync(RolUsuario.CollectionCenter);
        centroId = await CrearOrganizacionAsync(encargado, TipoOrganizacion.CentroAcopio);
    }

    public Task DisposeAsync() => fabrica.DisposeAsync().AsTask();

    // ---- Recogida ----

    [Fact]
    public async Task RecogidaSinReporte_GuardaLaRecogidaYDejaElLoteCollected()
    {
        var loteId = await PublicarYReservarAsync();

        var respuesta = await RecogerAsync(loteId, new { kgRecogidos = 76.5m, nota = "Todo ok" });

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal("COLLECTED", (await LeerAsync(respuesta)).GetProperty("estado").GetString());
        var (reserva, recogida, incidencias) = await fabrica.ConBaseAsync(async db =>
            (
                await db.Reservas.SingleAsync(r => r.LoteId == loteId),
                await db.Recogidas.SingleAsync(r => r.LoteId == loteId),
                await db.Incidencias.CountAsync(i => i.LoteId == loteId)
            )
        );
        Assert.Equal(EstadoReserva.Completed, reserva.Estado);
        Assert.Equal(76.5m, recogida.PesoRecogidoKg);
        Assert.Equal("Todo ok", recogida.Notas);
        Assert.Equal(reserva.Id, recogida.ReservaId);
        Assert.Equal(0, incidencias);
    }

    [Fact]
    public async Task RecogidaConContentMismatch_QuedaCollectedYCreaLaIncidencia()
    {
        var loteId = await PublicarYReservarAsync();

        var respuesta = await RecogerAsync(
            loteId,
            new { reporte = "CONTENT_MISMATCH", nota = "Había vidrio" }
        );

        Assert.Equal("COLLECTED", (await LeerAsync(respuesta)).GetProperty("estado").GetString());
        var incidencia = await fabrica.ConBaseAsync(db =>
            db.Incidencias.SingleAsync(i => i.LoteId == loteId)
        );
        Assert.Equal(TipoIncidencia.ContenidoNoCoincide, incidencia.Tipo);
        Assert.Equal("Había vidrio", incidencia.Descripcion);
        Assert.Equal(reciclador.Id, incidencia.ReportadoPor);
    }

    [Fact]
    public async Task RecogidaConNotAvailable_CierraElLoteSinRecogida()
    {
        var loteId = await PublicarYReservarAsync();

        var respuesta = await RecogerAsync(loteId, new { reporte = "NOT_AVAILABLE" });

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal("CLOSED", (await LeerAsync(respuesta)).GetProperty("estado").GetString());
        var (recogidas, incidencia, reserva) = await fabrica.ConBaseAsync(async db =>
            (
                await db.Recogidas.CountAsync(r => r.LoteId == loteId),
                await db.Incidencias.SingleAsync(i => i.LoteId == loteId),
                await db.Reservas.SingleAsync(r => r.LoteId == loteId)
            )
        );
        Assert.Equal(0, recogidas);
        Assert.Equal(TipoIncidencia.NoDisponible, incidencia.Tipo);
        Assert.Equal(EstadoReserva.Completed, reserva.Estado);
    }

    [Fact]
    public async Task RecogidaDeOtroReciclador_Da404()
    {
        var loteId = await PublicarYReservarAsync();
        var otro = await fabrica.CrearUsuarioAsync(RolUsuario.Recycler);

        var respuesta = await EnviarAsync(
            otro,
            $"/api/lotes/{loteId}/recogida",
            new { kgRecogidos = 10 }
        );

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }

    [Fact]
    public async Task RecogidaConLaReservaVencida_Da409ConEstadoPublished()
    {
        var loteId = await PublicarYReservarAsync();
        await fabrica.ConBaseAsync(async db =>
        {
            var reserva = await db.Reservas.SingleAsync(r => r.LoteId == loteId);
            reserva.ConfirmadaEn = DateTime.UtcNow.AddMinutes(-40);
            reserva.ExpiraEn = DateTime.UtcNow.AddMinutes(-10);
            return await db.SaveChangesAsync();
        });

        var respuesta = await RecogerAsync(loteId, new { kgRecogidos = 10 });

        Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
        var problema = await LeerAsync(respuesta);
        Assert.Equal("transicion_invalida", problema.GetProperty("codigo").GetString());
        Assert.Equal(
            "PUBLISHED",
            problema.GetProperty("detalle").GetProperty("estadoActual").GetString()
        );
    }

    [Fact]
    public async Task RecogidaConReporteDesconocido_Da400()
    {
        var loteId = await PublicarYReservarAsync();

        var respuesta = await RecogerAsync(loteId, new { reporte = "OTRO" });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Contains("reporte", await CamposAsync(respuesta));
    }

    // ---- Entrega ----

    [Fact]
    public async Task EntregaAntesDeLaRecogida_Da409()
    {
        var loteId = await PublicarYReservarAsync();

        var respuesta = await EntregarAsync(loteId, centroId);

        Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
        Assert.Equal("transicion_invalida", await CodigoAsync(respuesta));
    }

    [Fact]
    public async Task EntregaAUnCentroQueNoExiste_Da400()
    {
        var loteId = await PublicarReservarYRecogerAsync();

        var respuesta = await EntregarAsync(loteId, Guid.NewGuid());

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Contains("centroId", await CamposAsync(respuesta));
    }

    [Fact]
    public async Task Entrega_CreaLaEntregaYDejaElLoteDelivered()
    {
        var loteId = await PublicarReservarYRecogerAsync();

        var respuesta = await EntregarAsync(loteId, centroId);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal("DELIVERED", (await LeerAsync(respuesta)).GetProperty("estado").GetString());
        var entrega = await fabrica.ConBaseAsync(db =>
            db.Entregas.SingleAsync(e => e.LoteId == loteId)
        );
        Assert.Equal(centroId, entrega.CentroId);
        Assert.Equal(EstadoEntrega.Entregada, entrega.Estado);
        Assert.Equal(reciclador.Id, entrega.RecicladorId);
    }

    // ---- Recepción ----

    [Fact]
    public async Task RecepcionConRechazoSinMotivo_Da400()
    {
        var loteId = await HastaEntregaAsync();

        var respuesta = await RecibirAsync(
            encargado,
            loteId,
            new { kgRecibidos = 76, kgAceptados = 70 }
        );

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Contains("motivoRechazo", await CamposAsync(respuesta));
    }

    [Fact]
    public async Task RecepcionConAceptadosMayoresQueRecibidos_Da400()
    {
        var loteId = await HastaEntregaAsync();

        var respuesta = await RecibirAsync(
            encargado,
            loteId,
            new { kgRecibidos = 10, kgAceptados = 12 }
        );

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Contains("kgAceptados", await CamposAsync(respuesta));
    }

    [Fact]
    public async Task RecepcionParcial_CalculaRechazadosYDejaPartiallyRejected()
    {
        var loteId = await HastaEntregaAsync();

        var respuesta = await RecibirAsync(
            encargado,
            loteId,
            new
            {
                kgRecibidos = 76.0m,
                kgAceptados = 70.0m,
                motivoRechazo = "Cartón húmedo",
                precioPorKgAplicado = 1.2m,
            }
        );

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var dto = await LeerAsync(respuesta);
        Assert.Equal(6.0m, dto.GetProperty("kgRechazados").GetDecimal());
        Assert.Equal(centroId, dto.GetProperty("centroId").GetGuid());
        var (lote, entrega) = await fabrica.ConBaseAsync(async db =>
            (
                await db.Lotes.SingleAsync(l => l.Id == loteId),
                await db.Entregas.SingleAsync(e => e.LoteId == loteId)
            )
        );
        Assert.Equal(EstadoLote.PartiallyRejected, lote.Estado);
        Assert.Equal(EstadoEntrega.RechazadaParcial, entrega.Estado);
        Assert.Equal(84.00m, entrega.ValorReferencialBob);
        Assert.Null(entrega.PrecioAplicadoId);
        Assert.Equal(encargado.Id, entrega.RecibidoPor);
    }

    [Fact]
    public async Task RecepcionCompletaSinPrecio_UsaElPrecioVigenteDelCentro()
    {
        var precioId = await CrearPrecioAsync("CARDBOARD", 0.80m);
        var loteId = await HastaEntregaAsync();

        var respuesta = await RecibirAsync(
            encargado,
            loteId,
            new { kgRecibidos = 50m, kgAceptados = 50m }
        );

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var dto = await LeerAsync(respuesta);
        Assert.Equal(0.80m, dto.GetProperty("precioPorKgAplicado").GetDecimal());
        Assert.Equal(0m, dto.GetProperty("kgRechazados").GetDecimal());
        var (lote, entrega) = await fabrica.ConBaseAsync(async db =>
            (
                await db.Lotes.SingleAsync(l => l.Id == loteId),
                await db.Entregas.SingleAsync(e => e.LoteId == loteId)
            )
        );
        Assert.Equal(EstadoLote.Received, lote.Estado);
        Assert.Equal(EstadoEntrega.Recibida, entrega.Estado);
        Assert.Equal(precioId, entrega.PrecioAplicadoId);
        Assert.Equal(40.00m, entrega.ValorReferencialBob);
    }

    [Fact]
    public async Task RecepcionDeOtroCentro_Da404()
    {
        var loteId = await HastaEntregaAsync();
        var otroEncargado = await fabrica.CrearUsuarioAsync(RolUsuario.CollectionCenter);
        await CrearOrganizacionAsync(otroEncargado, TipoOrganizacion.CentroAcopio);

        var respuesta = await RecibirAsync(
            otroEncargado,
            loteId,
            new { kgRecibidos = 10, kgAceptados = 10 }
        );

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }

    [Fact]
    public async Task RecorridoCompleto_DejaLasCincoTransicionesEnElHistorial()
    {
        var loteId = await HastaEntregaAsync();
        await RecibirAsync(encargado, loteId, new { kgRecibidos = 8m, kgAceptados = 8m });

        var historial = await fabrica.ConBaseAsync(db =>
            db.HistorialEstadosLote.Where(h => h.LoteId == loteId)
                .OrderBy(h => h.Id)
                .Select(h => h.EstadoNuevo)
                .ToListAsync()
        );

        Assert.Equal(
            [
                EstadoLote.Published,
                EstadoLote.Reserved,
                EstadoLote.Collected,
                EstadoLote.Delivered,
                EstadoLote.Received,
            ],
            historial
        );

        // El centro ve la recepción en el detalle del lote.
        var detalle = await LeerAsync(await GetAsync(encargado, $"/api/lotes/{loteId}"));
        Assert.Equal(8m, detalle.GetProperty("recepcion").GetProperty("kgAceptados").GetDecimal());
    }

    // ---- Ayudas ----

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

    private async Task<long> CrearPrecioAsync(string material, decimal precio)
    {
        var fila = new PrecioCentro
        {
            CentroId = centroId,
            MaterialCodigo = material,
            PrecioPorKg = precio,
            CalidadRequerida = "Seco",
            Fuente = "Prueba",
            PublicadoPor = encargado.Id,
        };
        await fabrica.ConBaseAsync(db =>
        {
            db.PreciosCentro.Add(fila);
            return db.SaveChangesAsync();
        });
        return fila.Id;
    }

    private async Task<Guid> PublicarYReservarAsync()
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
        var publicado = await EnviarAsync(
            generador,
            "/api/lotes",
            new
            {
                id,
                fotoId = foto.Id,
                material = "CARDBOARD",
                contaminacion = "NONE",
                cantidad = new { valor = 8, unidad = "BOX" },
                ubicacion = new { lat = -17.7833m, lng = -63.1821m },
            }
        );
        Assert.Equal(HttpStatusCode.Created, publicado.StatusCode);
        var reservado = await EnviarAsync(reciclador, $"/api/lotes/{id}/reservas", null);
        Assert.Equal(HttpStatusCode.Created, reservado.StatusCode);
        return id;
    }

    private async Task<Guid> PublicarReservarYRecogerAsync()
    {
        var loteId = await PublicarYReservarAsync();
        var recogido = await RecogerAsync(loteId, new { kgRecogidos = 8m });
        Assert.Equal(HttpStatusCode.OK, recogido.StatusCode);
        return loteId;
    }

    private async Task<Guid> HastaEntregaAsync()
    {
        var loteId = await PublicarReservarYRecogerAsync();
        var entregado = await EntregarAsync(loteId, centroId);
        Assert.Equal(HttpStatusCode.OK, entregado.StatusCode);
        return loteId;
    }

    private Task<HttpResponseMessage> RecogerAsync(Guid loteId, object cuerpo) =>
        EnviarAsync(reciclador, $"/api/lotes/{loteId}/recogida", cuerpo);

    private Task<HttpResponseMessage> EntregarAsync(Guid loteId, Guid centro) =>
        EnviarAsync(reciclador, $"/api/lotes/{loteId}/entrega", new { centroId = centro });

    private Task<HttpResponseMessage> RecibirAsync(Usuario usuario, Guid loteId, object cuerpo) =>
        EnviarAsync(usuario, $"/api/lotes/{loteId}/recepcion", cuerpo);

    private Task<HttpResponseMessage> EnviarAsync(Usuario usuario, string ruta, object? cuerpo)
    {
        var peticion = new HttpRequestMessage(HttpMethod.Post, ruta);
        if (cuerpo is not null)
        {
            peticion.Content = JsonContent.Create(cuerpo);
        }
        peticion.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());
        return EnviarConTokenAsync(usuario, peticion);
    }

    private Task<HttpResponseMessage> GetAsync(Usuario usuario, string ruta) =>
        EnviarConTokenAsync(usuario, new HttpRequestMessage(HttpMethod.Get, ruta));

    private Task<HttpResponseMessage> EnviarConTokenAsync(
        Usuario usuario,
        HttpRequestMessage peticion
    )
    {
        peticion.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            FabricaConBase.TokenPara(usuario)
        );
        return fabrica.CreateClient().SendAsync(peticion);
    }

    private static async Task<JsonElement> LeerAsync(HttpResponseMessage respuesta) =>
        await respuesta.Content.ReadFromJsonAsync<JsonElement>();

    private static async Task<string> CodigoAsync(HttpResponseMessage respuesta) =>
        (await LeerAsync(respuesta)).GetProperty("codigo").GetString()!;

    private static async Task<List<string?>> CamposAsync(HttpResponseMessage respuesta) =>
        (await LeerAsync(respuesta))
            .GetProperty("detalle")
            .GetProperty("campos")
            .EnumerateArray()
            .Select(c => c.GetString())
            .ToList();
}
