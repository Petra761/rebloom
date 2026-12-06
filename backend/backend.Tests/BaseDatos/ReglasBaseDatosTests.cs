using Microsoft.EntityFrameworkCore;
using Rebloom.Api.Models;

namespace Rebloom.Tests.BaseDatos;

/// <summary>Reglas que impone PostgreSQL aunque el backend tenga un error.</summary>
[Collection(ColeccionBaseDatos.Nombre)]
public class ReglasBaseDatosTests(ContenedorPostgres postgres) : IAsyncLifetime
{
    private readonly FabricaConBase fabrica = new(postgres.CadenaPara("reglas"));

    public Task InitializeAsync() => fabrica.MigrarAsync();

    public Task DisposeAsync() => fabrica.DisposeAsync().AsTask();

    [Fact]
    public async Task Migracion_CargaLosCincoMateriales()
    {
        var codigos = await fabrica.ConBaseAsync(db =>
            db.Materiales.OrderBy(m => m.Orden).Select(m => m.Codigo).ToListAsync()
        );

        Assert.Equal(["PET", "CARDBOARD", "MIXED", "CONTAMINATED", "UNKNOWN"], codigos);
    }

    [Fact]
    public async Task DosReservasConfirmadas_DelMismoLote_SeRechazan()
    {
        var lote = await CrearLoteAsync();
        var reciclador = await fabrica.CrearUsuarioAsync(RolUsuario.Recycler);
        await fabrica.ConBaseAsync(db =>
        {
            db.Reservas.Add(NuevaReserva(lote.Id, reciclador.Id));
            return db.SaveChangesAsync();
        });

        var error = await Assert.ThrowsAsync<DbUpdateException>(() =>
            fabrica.ConBaseAsync(db =>
            {
                db.Reservas.Add(NuevaReserva(lote.Id, reciclador.Id));
                return db.SaveChangesAsync();
            })
        );

        Assert.Contains("uq_reserva_activa_por_lote", error.InnerException?.Message);
    }

    [Fact]
    public async Task LotePublicadoPorUnCentro_LoRechazaElTrigger()
    {
        var error = await Assert.ThrowsAsync<DbUpdateException>(() =>
            CrearLoteAsync(TipoOrganizacion.CentroAcopio)
        );

        Assert.Contains("no es de tipo negocio", error.InnerException?.Message);
    }

    [Fact]
    public async Task EnumsSeGuardanConLosCodigosDelContrato()
    {
        var lote = await CrearLoteAsync();

        var estado = await fabrica.ConBaseAsync(db =>
            db.Database.SqlQuery<string>(
                    $"SELECT estado::text AS \"Value\" FROM rebloom.lotes WHERE id = {lote.Id}"
                )
                .SingleAsync()
        );

        Assert.Equal("PUBLISHED", estado);
    }

    private static Reserva NuevaReserva(Guid loteId, Guid recicladorId) =>
        new()
        {
            LoteId = loteId,
            RecicladorId = recicladorId,
            ConfirmadaEn = DateTime.UtcNow,
            ExpiraEn = DateTime.UtcNow.AddMinutes(30),
        };

    private async Task<Lote> CrearLoteAsync(TipoOrganizacion tipo = TipoOrganizacion.Negocio)
    {
        var generador = await fabrica.CrearUsuarioAsync(RolUsuario.Generator);
        var organizacion = new Organizacion
        {
            Id = Guid.NewGuid(),
            Tipo = tipo,
            Nombre = "Organización de prueba",
        };
        var foto = new Foto
        {
            Id = Guid.NewGuid(),
            UsuarioId = generador.Id,
            Contenido = [0xFF, 0xD8, 0xFF],
            Bytes = 3,
            CapturadaEn = DateTime.UtcNow,
        };
        var lote = new Lote
        {
            Id = Guid.NewGuid(),
            OrganizacionId = organizacion.Id,
            CreadoPor = generador.Id,
            FotoId = foto.Id,
            MaterialCodigo = "CARDBOARD",
            CantidadDeclarada = 1,
            UnidadDeclarada = UnidadCantidad.Box,
            LatitudAprox = -17.784m,
            LongitudAprox = -63.182m,
        };
        await fabrica.ConBaseAsync(db =>
        {
            db.Organizaciones.Add(organizacion);
            db.Fotos.Add(foto);
            db.Lotes.Add(lote);
            return db.SaveChangesAsync();
        });
        return lote;
    }
}
