using Rebloom.Api.Models;

namespace Rebloom.Api.Repositories;

/// <summary>Acceso a <c>lotes</c>, con su ubicación exacta, reservas, entrega e historial.</summary>
public interface ILoteRepository
{
    /// <summary>Con seguimiento, para poder cambiarlo. Incluye ubicación, clasificación, reservas y entrega.</summary>
    Task<Lote?> BuscarAsync(Guid id, CancellationToken cancelacion);

    /// <summary>
    /// Guarda el lote (con su ubicación), su primera fila de historial y los demás cambios
    /// pendientes (la decisión de la clasificación) en un solo <c>SaveChanges</c>.
    /// Devuelve false si ya existe un lote con ese id.
    /// </summary>
    Task<bool> AgregarAsync(
        Lote lote,
        HistorialEstadoLote historial,
        CancellationToken cancelacion
    );

    /// <summary>
    /// Lotes PUBLISHED, de más reciente a más antiguo, opcionalmente de un material y dentro
    /// de una caja de coordenadas (sobre la ubicación aproximada). Sin seguimiento.
    /// </summary>
    Task<List<Lote>> ListarPublicadosAsync(
        string? material,
        (decimal LatMin, decimal LatMax, decimal LngMin, decimal LngMax)? caja,
        CancellationToken cancelacion
    );

    /// <summary>Lotes que publicó el usuario, de más reciente a más antiguo.</summary>
    Task<List<Lote>> ListarDeCreadorAsync(
        Guid usuarioId,
        int maximo,
        CancellationToken cancelacion
    );

    /// <summary>
    /// Lotes con una reserva del reciclador CONFIRMED o COMPLETED, de la reserva más reciente
    /// a la más antigua.
    /// </summary>
    Task<List<Lote>> ListarReservadosPorAsync(
        Guid recicladorId,
        int maximo,
        CancellationToken cancelacion
    );

    /// <summary>
    /// Lotes con una reserva CONFIRMED cuyo <c>expira_en</c> ya pasó, con seguimiento y solo
    /// esas reservas cargadas. Si se da <paramref name="loteId"/>, solo ese lote.
    /// </summary>
    Task<List<Lote>> ListarConReservaVencidaAsync(
        DateTime ahora,
        Guid? loteId,
        CancellationToken cancelacion
    );

    /// <summary>Agrega una fila de historial; se guarda con <see cref="GuardarCambiosAsync"/>.</summary>
    void AgregarHistorial(HistorialEstadoLote historial);

    /// <summary>
    /// Guarda los cambios pendientes. Devuelve false si otra petición cambió un lote antes
    /// (choque de <c>version</c>); en ese caso descarta los cambios pendientes.
    /// </summary>
    Task<bool> GuardarCambiosAsync(CancellationToken cancelacion);
}
