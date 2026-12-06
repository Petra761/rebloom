using Rebloom.Api.Models;

namespace Rebloom.Api.Repositories;

/// <summary>Acceso a la tabla <c>claves_idempotencia</c>.</summary>
public interface IClaveIdempotenciaRepository
{
    Task<ClaveIdempotencia?> BuscarAsync(Guid clave, Guid usuarioId, CancellationToken cancelacion);

    /// <summary>Guarda la clave. Devuelve false si otra petición ya la guardó (choque de clave primaria).</summary>
    Task<bool> AgregarAsync(ClaveIdempotencia registro, CancellationToken cancelacion);

    Task BorrarAsync(ClaveIdempotencia registro, CancellationToken cancelacion);
}
