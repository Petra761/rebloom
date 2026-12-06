namespace Rebloom.Api.Services.Lotes;

/// <summary>
/// Vence las reservas CONFIRMED cuyo plazo pasó, sin tareas programadas: se llama antes de leer
/// o cambiar lotes (contrato, "Modelo de datos"). La usan los lotes (parte 4) y las reservas (parte 5).
/// </summary>
public interface IVencimientoReservas
{
    /// <summary>
    /// Pasa las reservas vencidas a EXPIRED y sus lotes de RESERVED a PUBLISHED, con historial
    /// de origen sistema. Con <paramref name="loteId"/>, solo las de ese lote.
    /// </summary>
    Task VencerAsync(Guid? loteId, CancellationToken cancelacion);
}
