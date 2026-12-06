using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Rebloom.Api.Models;

namespace Rebloom.Tests.BaseDatos;

[Collection(ColeccionBaseDatos.Nombre)]
public class ReservasTests(ContenedorPostgres postgres) : IAsyncLifetime
{
    private readonly FabricaConBase fabrica = new(postgres.CadenaPara("reservas"));
    private Usuario generador = null!;
    private Usuario reciclador = null!;

    public async Task InitializeAsync()
    {
        await fabrica.MigrarAsync();
        generador = await fabrica.CrearUsuarioAsync(RolUsuario.Generator);
        await CrearNegocioAsync(generador);
        reciclador = await fabrica.CrearUsuarioAsync(RolUsuario.Recycler);
    }

    public Task DisposeAsync() => fabrica.DisposeAsync().AsTask();

    [Fact]
    public async Task Reservar_CreaLaReservaYPasaElLoteAReserved()
    {
        var loteId = await PublicarAsync();

        var respuesta = await ReservarAsync(reciclador, loteId);

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var dto = await LeerAsync(respuesta);
        Assert.Equal(loteId, dto.GetProperty("loteId").GetGuid());
        Assert.Equal("CONFIRMED", dto.GetProperty("estado").GetString());
        var creada = dto.GetProperty("creadaEn").GetDateTime();
        Assert.Equal(TimeSpan.FromMinutes(30), dto.GetProperty("expiraEn").GetDateTime() - creada);

        var (lote, ultima) = await fabrica.ConBaseAsync(async db =>
            (
                await db.Lotes.SingleAsync(l => l.Id == loteId),
                await db
                    .HistorialEstadosLote.Where(h => h.LoteId == loteId)
                    .OrderByDescending(h => h.Id)
                    .FirstAsync()
            )
        );
        Assert.Equal(EstadoLote.Reserved, lote.Estado);
        Assert.Equal(2, lote.Version);
        Assert.Equal(EstadoLote.Reserved, ultima.EstadoNuevo);
        Assert.Equal(reciclador.Id, ultima.CambiadoPor);
    }

    [Fact]
    public async Task DosReservasSimultaneas_UnaGanaYLaOtraRecibe409()
    {
        var loteId = await PublicarAsync();
        var otro = await fabrica.CrearUsuarioAsync(RolUsuario.Recycler);

        var respuestas = await Task.WhenAll(
            ReservarAsync(reciclador, loteId),
            ReservarAsync(otro, loteId)
        );

        var estados = respuestas.Select(r => r.StatusCode).OrderBy(s => s).ToList();
        Assert.Equal([HttpStatusCode.Created, HttpStatusCode.Conflict], estados);
        var perdedora = respuestas.Single(r => r.StatusCode == HttpStatusCode.Conflict);
        Assert.Equal("lote_no_disponible", await CodigoAsync(perdedora));
        Assert.Equal(
            1,
            await fabrica.ConBaseAsync(db =>
                db.Reservas.CountAsync(r =>
                    r.LoteId == loteId && r.Estado == EstadoReserva.Confirmed
                )
            )
        );
    }

    [Fact]
    public async Task ReservarUnLoteReservadoPorOtro_Da409()
    {
        var loteId = await PublicarAsync();
        var otro = await fabrica.CrearUsuarioAsync(RolUsuario.Recycler);
        await ReservarAsync(otro, loteId);

        var respuesta = await ReservarAsync(reciclador, loteId);

        Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
        Assert.Equal("lote_no_disponible", await CodigoAsync(respuesta));
    }

    [Fact]
    public async Task ElMismoRecicladorRepite_RecibeLaMismaReserva()
    {
        var loteId = await PublicarAsync();

        var primera = await LeerAsync(await ReservarAsync(reciclador, loteId));
        var segunda = await ReservarAsync(reciclador, loteId); // otra Idempotency-Key

        Assert.Equal(HttpStatusCode.Created, segunda.StatusCode);
        Assert.Equal(
            primera.GetProperty("id").GetGuid(),
            (await LeerAsync(segunda)).GetProperty("id").GetGuid()
        );
    }

    [Fact]
    public async Task ReservarLoteCerradoOInexistente_Da409Y404()
    {
        var loteId = await PublicarAsync();
        await EnviarAsync(generador, HttpMethod.Post, $"/api/lotes/{loteId}/cierre", null);

        var cerrado = await ReservarAsync(reciclador, loteId);
        var inexistente = await ReservarAsync(reciclador, Guid.NewGuid());

        Assert.Equal(HttpStatusCode.Conflict, cerrado.StatusCode);
        Assert.Equal("lote_no_disponible", await CodigoAsync(cerrado));
        Assert.Equal(HttpStatusCode.NotFound, inexistente.StatusCode);
    }

    [Fact]
    public async Task ReservaVencida_LiberaElLoteYOtroLoPuedeReservar()
    {
        var loteId = await PublicarAsync();
        await ReservarAsync(reciclador, loteId);
        await fabrica.ConBaseAsync(async db =>
        {
            var reserva = await db.Reservas.SingleAsync(r => r.LoteId == loteId);
            reserva.ConfirmadaEn = DateTime.UtcNow.AddMinutes(-40);
            reserva.ExpiraEn = DateTime.UtcNow.AddMinutes(-10);
            return await db.SaveChangesAsync();
        });
        var otro = await fabrica.CrearUsuarioAsync(RolUsuario.Recycler);

        var respuesta = await ReservarAsync(otro, loteId);

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var reservas = await fabrica.ConBaseAsync(db =>
            db.Reservas.Where(r => r.LoteId == loteId).ToListAsync()
        );
        Assert.Contains(reservas, r =>
            r.RecicladorId == reciclador.Id && r.Estado == EstadoReserva.Expired
        );
        Assert.Contains(reservas, r =>
            r.RecicladorId == otro.Id && r.Estado == EstadoReserva.Confirmed
        );
    }

    [Fact]
    public async Task Cancelar_DevuelveElLoteAPublishedYOtroRecicladorRecibe404()
    {
        var loteId = await PublicarAsync();
        await ReservarAsync(reciclador, loteId);
        var otro = await fabrica.CrearUsuarioAsync(RolUsuario.Recycler);

        var ajena = await CancelarAsync(otro, loteId);
        var propia = await CancelarAsync(reciclador, loteId);
        var repetida = await CancelarAsync(reciclador, loteId);

        Assert.Equal(HttpStatusCode.NotFound, ajena.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, propia.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, repetida.StatusCode);
        var (lote, reserva) = await fabrica.ConBaseAsync(async db =>
            (
                await db.Lotes.SingleAsync(l => l.Id == loteId),
                await db.Reservas.SingleAsync(r => r.LoteId == loteId)
            )
        );
        Assert.Equal(EstadoLote.Published, lote.Estado);
        Assert.Equal(3, lote.Version);
        Assert.Equal(EstadoReserva.Cancelled, reserva.Estado);
        Assert.NotNull(reserva.FinalizadaEn);
    }

    [Fact]
    public async Task UnGeneradorNoPuedeReservar()
    {
        var loteId = await PublicarAsync();

        var respuesta = await ReservarAsync(generador, loteId);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    // ---- Ayudas ----

    private Task<int> CrearNegocioAsync(Usuario responsable)
    {
        var negocio = new Organizacion
        {
            Id = Guid.NewGuid(),
            Tipo = TipoOrganizacion.Negocio,
            Nombre = "Negocio de prueba",
        };
        negocio.Miembros.Add(
            new MiembroOrganizacion { UsuarioId = responsable.Id, EsResponsable = true }
        );
        return fabrica.ConBaseAsync(db =>
        {
            db.Organizaciones.Add(negocio);
            return db.SaveChangesAsync();
        });
    }

    private async Task<Guid> PublicarAsync()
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
        var respuesta = await EnviarAsync(
            generador,
            HttpMethod.Post,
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
        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        return id;
    }

    private Task<HttpResponseMessage> ReservarAsync(Usuario usuario, Guid loteId) =>
        EnviarAsync(usuario, HttpMethod.Post, $"/api/lotes/{loteId}/reservas", null);

    private Task<HttpResponseMessage> CancelarAsync(Usuario usuario, Guid loteId) =>
        EnviarAsync(usuario, HttpMethod.Delete, $"/api/lotes/{loteId}/reservas/actual", null);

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
        peticion.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            FabricaConBase.TokenPara(usuario)
        );
        peticion.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());
        return fabrica.CreateClient().SendAsync(peticion);
    }

    private static async Task<JsonElement> LeerAsync(HttpResponseMessage respuesta) =>
        await respuesta.Content.ReadFromJsonAsync<JsonElement>();

    private static async Task<string> CodigoAsync(HttpResponseMessage respuesta) =>
        (await LeerAsync(respuesta)).GetProperty("codigo").GetString()!;
}
