using NpgsqlTypes;

namespace Rebloom.Api.Models;

/// <summary>Estado de la reserva; valores del contrato (enum <c>estado_reserva</c>).</summary>
public enum EstadoReserva
{
    [PgName("CONFIRMED")]
    Confirmed,

    [PgName("EXPIRED")]
    Expired,

    [PgName("CANCELLED")]
    Cancelled,

    [PgName("COMPLETED")]
    Completed,
}
