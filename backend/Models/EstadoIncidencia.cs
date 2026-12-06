using NpgsqlTypes;

namespace Rebloom.Api.Models;

/// <summary>Estado de la incidencia (enum <c>estado_incidencia</c>).</summary>
public enum EstadoIncidencia
{
    Abierta,
    EnRevision,
    Resuelta,
    Descartada,
}
