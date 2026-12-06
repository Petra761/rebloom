using Rebloom.Api.Models;

namespace Rebloom.Api.Repositories;

/// <summary>Acceso a <c>lotes</c>, con su ubicación exacta, reservas, entrega e historial.</summary>
public interface ILoteRepository
{
    /// <summary>Con seguimiento, para poder cambiarlo. Incluye ubicación, clasificación, reservas (con su recogida) y entrega.</summary>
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

    /// <summary>Lotes DELIVERED cuya entrega es al centro, de la entrega más reciente a la más antigua.</summary>
    Task<List<Lote>> ListarEntregadosACentroAsync(
        Guid centroId,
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

    /// <summary>Agrega una reserva; se guarda con <see cref="GuardarCambiosAsync"/>, junto al lote.</summary>
    void AgregarReserva(Reserva reserva);

    /// <summary>Agrega una recogida; se guarda junto al lote.</summary>
    void AgregarRecogida(Recogida recogida);

    /// <summary>Agrega una entrega; se guarda junto al lote.</summary>
    void AgregarEntrega(Entrega entrega);

    /// <summary>Agrega una incidencia (reporte de la recogida); se guarda junto al lote.</summary>
    void AgregarIncidencia(Incidencia incidencia);

    /// <summary>
    /// Guarda los cambios pendientes. Devuelve false si otra petición cambió un lote antes
    /// (choque de <c>version</c>) o ya creó la reserva activa del lote (índice
    /// <c>uq_reserva_activa_por_lote</c>); en ese caso descarta los cambios pendientes.
    /// </summary>
    Task<bool> GuardarCambiosAsync(CancellationToken cancelacion);
}
