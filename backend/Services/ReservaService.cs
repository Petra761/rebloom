using Rebloom.Api.Dtos;
using Rebloom.Api.Infraestructura;
using Rebloom.Api.Models;
using Rebloom.Api.Repositories;
using Rebloom.Api.Services.Lotes;

namespace Rebloom.Api.Services;

/// <summary>
/// La reserva, el cambio del lote y el historial se guardan en un solo <c>SaveChanges</c> (una
/// transacción). Si dos recicladores reservan a la vez, el token <c>version</c> del lote o el índice
/// <c>uq_reserva_activa_por_lote</c> hacen fallar al segundo, que recibe 409.
/// </summary>
public class ReservaService(
    ILoteRepository lotes,
    IVencimientoReservas vencimiento,
    TimeProvider reloj
) : IReservaService
{
    public static readonly TimeSpan Duracion = TimeSpan.FromMinutes(30);

    public async Task<ReservaDto> ReservarAsync(
        Guid loteId,
        Guid recicladorId,
        CancellationToken cancelacion
    )
    {
        await vencimiento.VencerAsync(loteId, cancelacion);
        var lote = await lotes.BuscarAsync(loteId, cancelacion) ?? throw NoEncontrado();

        // Un reintento del mismo reciclador (con otra Idempotency-Key) recibe su reserva.
        var vigente = lote.Reservas.FirstOrDefault(r => r.Estado == EstadoReserva.Confirmed);
        if (vigente is not null && vigente.RecicladorId == recicladorId)
        {
            return ADto(vigente);
        }
        if (!TransicionesLote.EsPosible(lote.Estado, AccionLote.Reservar))
        {
            throw NoDisponible();
        }

        var ahora = EnMicrosegundos(reloj.GetUtcNow().UtcDateTime);
        var reserva = new Reserva
        {
            Id = Guid.NewGuid(),
            LoteId = loteId,
            RecicladorId = recicladorId,
            Estado = EstadoReserva.Confirmed,
            ConfirmadaEn = ahora,
            ExpiraEn = ahora + Duracion,
        };
        lotes.AgregarReserva(reserva);
        lotes.AgregarHistorial(
            TransicionesLote.Aplicar(
                lote,
                AccionLote.Reservar,
                recicladorId,
                OrigenCambio.App,
                ahora
            )
        );
        if (!await lotes.GuardarCambiosAsync(cancelacion))
        {
            throw NoDisponible();
        }
        return ADto(reserva);
    }

    public async Task CancelarAsync(Guid loteId, Guid recicladorId, CancellationToken cancelacion)
    {
        await vencimiento.VencerAsync(loteId, cancelacion);
        var lote = await lotes.BuscarAsync(loteId, cancelacion) ?? throw NoEncontrado();
        var reserva = lote.Reservas.FirstOrDefault(r =>
            r.Estado == EstadoReserva.Confirmed && r.RecicladorId == recicladorId
        ) ?? throw NoEncontrado();

        var ahora = EnMicrosegundos(reloj.GetUtcNow().UtcDateTime);
        reserva.Estado = EstadoReserva.Cancelled;
        reserva.FinalizadaEn = ahora;
        lotes.AgregarHistorial(
            TransicionesLote.Aplicar(
                lote,
                AccionLote.LiberarReserva,
                recicladorId,
                OrigenCambio.App,
                ahora,
                "Reserva cancelada"
            )
        );
        if (!await lotes.GuardarCambiosAsync(cancelacion))
        {
            // Otra petición cambió el lote antes: se informa el estado que tiene ahora.
            var actual = await lotes.BuscarAsync(loteId, cancelacion);
            throw TransicionesLote.TransicionInvalida(actual?.Estado ?? lote.Estado);
        }
    }

    /// <summary>También lo usa el detalle del lote, para no repetir el mapeo.</summary>
    public static ReservaDto ADto(Reserva r) =>
        new(r.Id, r.LoteId, CodigosLote.DeEstadoReserva(r.Estado), r.ConfirmadaEn, r.ExpiraEn);

    private static ErrorDeNegocio NoEncontrado() =>
        new(CodigosError.NoEncontrado, StatusCodes.Status404NotFound);

    private static ErrorDeNegocio NoDisponible() =>
        new(CodigosError.LoteNoDisponible, StatusCodes.Status409Conflict);

    /// <summary>PostgreSQL guarda microsegundos: así la respuesta de ahora es igual a la que se lee después.</summary>
    private static DateTime EnMicrosegundos(DateTime fecha) =>
        new(fecha.Ticks - fecha.Ticks % 10, fecha.Kind);
}
