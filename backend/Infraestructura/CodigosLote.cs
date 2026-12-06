using Rebloom.Api.Models;

namespace Rebloom.Api.Infraestructura;

/// <summary>Códigos del contrato para el estado del lote, la unidad y la reserva, y su conversión a enums.</summary>
public static class CodigosLote
{
    public static string DeEstado(EstadoLote estado) =>
        estado switch
        {
            EstadoLote.Published => "PUBLISHED",
            EstadoLote.Reserved => "RESERVED",
            EstadoLote.Collected => "COLLECTED",
            EstadoLote.Delivered => "DELIVERED",
            EstadoLote.Received => "RECEIVED",
            EstadoLote.PartiallyRejected => "PARTIALLY_REJECTED",
            EstadoLote.Closed => "CLOSED",
            _ => throw new ArgumentOutOfRangeException(nameof(estado), estado, null),
        };

    public static string DeUnidad(UnidadCantidad unidad) =>
        unidad switch
        {
            UnidadCantidad.Kg => "KG",
            UnidadCantidad.Bag => "BAG",
            UnidadCantidad.Box => "BOX",
            UnidadCantidad.Sack => "SACK",
            _ => throw new ArgumentOutOfRangeException(nameof(unidad), unidad, null),
        };

    /// <summary>Devuelve null si el código no es una unidad del contrato.</summary>
    public static UnidadCantidad? AUnidad(string? codigo) =>
        codigo switch
        {
            "KG" => UnidadCantidad.Kg,
            "BAG" => UnidadCantidad.Bag,
            "BOX" => UnidadCantidad.Box,
            "SACK" => UnidadCantidad.Sack,
            _ => null,
        };

    /// <summary>
    /// Reporte de la recogida (<c>NOT_AVAILABLE</c>, <c>CONTENT_MISMATCH</c>) como tipo de incidencia.
    /// Devuelve null si el código no es un reporte del contrato.
    /// </summary>
    public static TipoIncidencia? AReporte(string? codigo) =>
        codigo switch
        {
            "NOT_AVAILABLE" => TipoIncidencia.NoDisponible,
            "CONTENT_MISMATCH" => TipoIncidencia.ContenidoNoCoincide,
            _ => null,
        };

    public static string DeEstadoReserva(EstadoReserva estado) =>
        estado switch
        {
            EstadoReserva.Confirmed => "CONFIRMED",
            EstadoReserva.Expired => "EXPIRED",
            EstadoReserva.Cancelled => "CANCELLED",
            EstadoReserva.Completed => "COMPLETED",
            _ => throw new ArgumentOutOfRangeException(nameof(estado), estado, null),
        };
}
