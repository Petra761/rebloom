using Microsoft.EntityFrameworkCore;
using Npgsql;
using Rebloom.Api.Data;
using Rebloom.Api.Models;

namespace Rebloom.Api.Repositories;

public class LoteRepository(AppDbContext db) : ILoteRepository
{
    public Task<Lote?> BuscarAsync(Guid id, CancellationToken cancelacion) =>
        db
            .Lotes.Include(l => l.Ubicacion)
            .Include(l => l.Clasificacion)
            .Include(l => l.Reservas)
                .ThenInclude(r => r.Recogida)
            .Include(l => l.Entrega)
            .AsSplitQuery()
            .FirstOrDefaultAsync(l => l.Id == id, cancelacion);

    public async Task<bool> AgregarAsync(
        Lote lote,
        HistorialEstadoLote historial,
        CancellationToken cancelacion
    )
    {
        db.Lotes.Add(lote);
        db.HistorialEstadosLote.Add(historial);
        try
        {
            await db.SaveChangesAsync(cancelacion);
            return true;
        }
        catch (DbUpdateException ex)
            when (ex.InnerException
                    is PostgresException
                    {
                        SqlState: PostgresErrorCodes.UniqueViolation,
                        ConstraintName: "pk_lotes",
                    }
            )
        {
            db.ChangeTracker.Clear();
            return false;
        }
    }

    public Task<List<Lote>> ListarPublicadosAsync(
        string? material,
        (decimal LatMin, decimal LatMax, decimal LngMin, decimal LngMax)? caja,
        CancellationToken cancelacion
    )
    {
        var consulta = db.Lotes.AsNoTracking().Where(l => l.Estado == EstadoLote.Published);
        if (material is not null)
        {
            consulta = consulta.Where(l => l.MaterialCodigo == material);
        }
        if (caja is { } c)
        {
            consulta = consulta.Where(l =>
                l.LatitudAprox >= c.LatMin
                && l.LatitudAprox <= c.LatMax
                && l.LongitudAprox >= c.LngMin
                && l.LongitudAprox <= c.LngMax
            );
        }
        return consulta.OrderByDescending(l => l.PublicadoEn).ToListAsync(cancelacion);
    }

    public Task<List<Lote>> ListarDeCreadorAsync(
        Guid usuarioId,
        int maximo,
        CancellationToken cancelacion
    ) =>
        db
            .Lotes.AsNoTracking()
            .Where(l => l.CreadoPor == usuarioId)
            .OrderByDescending(l => l.PublicadoEn)
            .Take(maximo)
            .ToListAsync(cancelacion);

    public Task<List<Lote>> ListarReservadosPorAsync(
        Guid recicladorId,
        int maximo,
        CancellationToken cancelacion
    ) =>
        db
            .Lotes.AsNoTracking()
            .Select(l => new
            {
                Lote = l,
                UltimaReserva = l
                    .Reservas.Where(r =>
                        r.RecicladorId == recicladorId
                        && (
                            r.Estado == EstadoReserva.Confirmed
                            || r.Estado == EstadoReserva.Completed
                        )
                    )
                    .Max(r => (DateTime?)r.ConfirmadaEn),
            })
            .Where(x => x.UltimaReserva != null)
            .OrderByDescending(x => x.UltimaReserva)
            .Take(maximo)
            .Select(x => x.Lote)
            .ToListAsync(cancelacion);

    public Task<List<Lote>> ListarEntregadosACentroAsync(
        Guid centroId,
        int maximo,
        CancellationToken cancelacion
    ) =>
        db
            .Lotes.AsNoTracking()
            .Where(l => l.Estado == EstadoLote.Delivered && l.Entrega!.CentroId == centroId)
            .OrderByDescending(l => l.Entrega!.EntregadoEn)
            .Take(maximo)
            .ToListAsync(cancelacion);

    public Task<List<Lote>> ListarConReservaVencidaAsync(
        DateTime ahora,
        Guid? loteId,
        CancellationToken cancelacion
    )
    {
        var consulta = db.Lotes.Where(l =>
            l.Reservas.Any(r => r.Estado == EstadoReserva.Confirmed && r.ExpiraEn < ahora)
        );
        if (loteId is { } id)
        {
            consulta = consulta.Where(l => l.Id == id);
        }
        return consulta
            .Include(l =>
                l.Reservas.Where(r => r.Estado == EstadoReserva.Confirmed && r.ExpiraEn < ahora)
            )
            .ToListAsync(cancelacion);
    }

    public void AgregarHistorial(HistorialEstadoLote historial) =>
        db.HistorialEstadosLote.Add(historial);

    public async Task<bool> GuardarCambiosAsync(CancellationToken cancelacion)
    {
        try
        {
            await db.SaveChangesAsync(cancelacion);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            db.ChangeTracker.Clear();
            return false;
        }
        catch (DbUpdateException ex)
            when (ex.InnerException
                    is PostgresException
                    {
                        SqlState: PostgresErrorCodes.UniqueViolation,
                        ConstraintName: IndiceReservaActiva,
                    }
            )
        {
            // Otra transacción creó la reserva activa del lote a la vez.
            db.ChangeTracker.Clear();
            return false;
        }
    }

    public void AgregarReserva(Reserva reserva) => db.Reservas.Add(reserva);

    public void AgregarRecogida(Recogida recogida) => db.Recogidas.Add(recogida);

    public void AgregarEntrega(Entrega entrega) => db.Entregas.Add(entrega);

    public void AgregarIncidencia(Incidencia incidencia) => db.Incidencias.Add(incidencia);

    private const string IndiceReservaActiva = "uq_reserva_activa_por_lote";
}
