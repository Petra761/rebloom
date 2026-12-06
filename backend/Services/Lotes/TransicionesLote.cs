using Rebloom.Api.Infraestructura;
using Rebloom.Api.Models;

namespace Rebloom.Api.Services.Lotes;

/// <summary>
/// Máquina de estados del lote (contrato, "Transiciones del lote"). Es pura: cambia la entidad y
/// devuelve la fila de historial, pero no guarda. Quien la llama guarda lote e historial juntos;
/// el token de concurrencia <c>version</c> detecta si otra petición cambió el lote antes.
/// </summary>
public static class TransicionesLote
{
    private static readonly Dictionary<AccionLote, (EstadoLote Desde, EstadoLote Hacia)> Tabla =
        new()
        {
            [AccionLote.Reservar] = (EstadoLote.Published, EstadoLote.Reserved),
            [AccionLote.LiberarReserva] = (EstadoLote.Reserved, EstadoLote.Published),
            [AccionLote.Recoger] = (EstadoLote.Reserved, EstadoLote.Collected),
            [AccionLote.ReportarNoDisponible] = (EstadoLote.Reserved, EstadoLote.Closed),
            [AccionLote.Entregar] = (EstadoLote.Collected, EstadoLote.Delivered),
            [AccionLote.RecibirCompleto] = (EstadoLote.Delivered, EstadoLote.Received),
            [AccionLote.RecibirConRechazo] = (EstadoLote.Delivered, EstadoLote.PartiallyRejected),
            [AccionLote.Retirar] = (EstadoLote.Published, EstadoLote.Closed),
        };

    public static EstadoLote Origen(AccionLote accion) => Buscar(accion).Desde;

    public static EstadoLote Destino(AccionLote accion) => Buscar(accion).Hacia;

    public static bool EsPosible(EstadoLote actual, AccionLote accion) =>
        Buscar(accion).Desde == actual;

    /// <summary>
    /// Aplica la acción: cambia el estado, incrementa <c>Version</c> y devuelve el historial a guardar.
    /// Si no corresponde al estado actual lanza <c>409 transicion_invalida</c> con <c>estadoActual</c>.
    /// </summary>
    public static HistorialEstadoLote Aplicar(
        Lote lote,
        AccionLote accion,
        Guid? usuarioId,
        OrigenCambio origen,
        DateTime ahora,
        string? detalle = null
    )
    {
        if (!EsPosible(lote.Estado, accion))
        {
            throw TransicionInvalida(lote.Estado);
        }

        var anterior = lote.Estado;
        lote.Estado = Destino(accion);
        lote.Version++;
        lote.ActualizadoEn = ahora;
        return new HistorialEstadoLote
        {
            LoteId = lote.Id,
            EstadoAnterior = anterior,
            EstadoNuevo = lote.Estado,
            CambiadoPor = usuarioId,
            Origen = origen,
            Detalle = detalle,
            CreadoEn = ahora,
        };
    }

    /// <summary>Primera fila del historial de un lote nuevo (<c>null → PUBLISHED</c>).</summary>
    public static HistorialEstadoLote RegistrarPublicacion(
        Lote lote,
        Guid usuarioId,
        DateTime ahora
    ) =>
        new()
        {
            LoteId = lote.Id,
            EstadoAnterior = null,
            EstadoNuevo = EstadoLote.Published,
            CambiadoPor = usuarioId,
            Origen = OrigenCambio.App,
            CreadoEn = ahora,
        };

    /// <summary>
    /// Error 409 con el estado actual, para una transición no permitida o para un choque
    /// de <c>version</c> (otra petición cambió el lote antes).
    /// </summary>
    public static ErrorDeNegocio TransicionInvalida(EstadoLote estadoActual) =>
        new(
            CodigosError.TransicionInvalida,
            StatusCodes.Status409Conflict,
            new { estadoActual = CodigosLote.DeEstado(estadoActual) }
        );

    private static (EstadoLote Desde, EstadoLote Hacia) Buscar(AccionLote accion) =>
        Tabla.TryGetValue(accion, out var transicion)
            ? transicion
            : throw new ArgumentOutOfRangeException(nameof(accion), accion, null);
}
