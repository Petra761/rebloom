using Rebloom.Api.Dtos;

namespace Rebloom.Api.Services;

/// <summary>Recogida, entrega y recepción de un lote (contrato, "Operación del lote").</summary>
public interface IOperacionLoteService
{
    /// <summary>
    /// El reciclador con la reserva vigente registra la recogida. Con <c>NOT_AVAILABLE</c> el lote
    /// queda CLOSED y no hay recogida; si no, COLLECTED.
    /// </summary>
    Task<LoteDetalleDto> RecogerAsync(
        Guid loteId,
        Guid recicladorId,
        RegistrarRecogidaDto datos,
        CancellationToken cancelacion
    );

    /// <summary>El reciclador de la recogida entrega el lote en un centro: DELIVERED.</summary>
    Task<LoteDetalleDto> EntregarAsync(
        Guid loteId,
        Guid recicladorId,
        RegistrarEntregaDto datos,
        CancellationToken cancelacion
    );

    /// <summary>
    /// Un miembro del centro de la entrega confirma lo recibido: RECEIVED o PARTIALLY_REJECTED.
    /// </summary>
    Task<RecepcionDto> RecibirAsync(
        Guid loteId,
        Guid usuarioId,
        RegistrarRecepcionDto datos,
        CancellationToken cancelacion
    );
}
