using Rebloom.Api.Dtos;

namespace Rebloom.Api.Services;

/// <summary>Reservas de 30 minutos de un lote (contrato, "Operación del lote").</summary>
public interface IReservaService
{
    /// <summary>
    /// Reserva el lote si sigue PUBLISHED; si otra persona ganó, <c>409 lote_no_disponible</c>.
    /// Si el mismo reciclador ya tiene la reserva vigente, la devuelve.
    /// </summary>
    Task<ReservaDto> ReservarAsync(Guid loteId, Guid recicladorId, CancellationToken cancelacion);

    /// <summary>Cancela la reserva vigente del reciclador; el lote vuelve a PUBLISHED.</summary>
    Task CancelarAsync(Guid loteId, Guid recicladorId, CancellationToken cancelacion);
}
