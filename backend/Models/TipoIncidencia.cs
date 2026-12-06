using NpgsqlTypes;

namespace Rebloom.Api.Models;

/// <summary>Tipo de incidencia (enum <c>tipo_incidencia</c>).</summary>
public enum TipoIncidencia
{
    NoDisponible,
    ContenidoNoCoincide,
    Contaminado,
    InformacionPrivada,
    Otro,
}
