using NpgsqlTypes;

namespace Rebloom.Api.Models;

/// <summary>Estado del lote en el servidor; valores del contrato (enum <c>estado_lote</c>).</summary>
public enum EstadoLote
{
    [PgName("PUBLISHED")]
    Published,

    [PgName("RESERVED")]
    Reserved,

    [PgName("COLLECTED")]
    Collected,

    [PgName("DELIVERED")]
    Delivered,

    [PgName("RECEIVED")]
    Received,

    [PgName("PARTIALLY_REJECTED")]
    PartiallyRejected,

    [PgName("CLOSED")]
    Closed,
}
