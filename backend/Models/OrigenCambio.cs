using NpgsqlTypes;

namespace Rebloom.Api.Models;

/// <summary>Desde dónde se hizo un cambio de estado (enum <c>origen_cambio</c>).</summary>
public enum OrigenCambio
{
    App,
    SyncOffline,
    Sistema,
    Admin,
}
