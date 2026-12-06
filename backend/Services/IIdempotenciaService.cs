using Rebloom.Api.Models;

namespace Rebloom.Api.Services;

/// <summary>Reglas de la Idempotency-Key: vigencia de 24 h y respuesta guardada.</summary>
public interface IIdempotenciaService
{
    /// <summary>La clave guardada si sigue vigente; una vencida se borra y se trata como nueva.</summary>
    Task<ClaveIdempotencia?> BuscarVigenteAsync(
        Guid clave,
        Guid usuarioId,
        CancellationToken cancelacion
    );

    /// <summary>Indica si una clave guardada corresponde a la misma operación (ruta y cuerpo).</summary>
    bool EsMismaOperacion(ClaveIdempotencia guardada, string ruta, string hashCuerpo);

    /// <summary>Guarda una respuesta 2xx. Las demás no se guardan, para que el reintento se ejecute.</summary>
    Task GuardarAsync(
        Guid clave,
        Guid usuarioId,
        string ruta,
        string hashCuerpo,
        int estadoHttp,
        string? respuesta,
        CancellationToken cancelacion
    );
}
