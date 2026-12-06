namespace Rebloom.Api.Models;

/// <summary>
/// Idempotency-Key de un POST o PUT con su respuesta (tabla <c>claves_idempotencia</c>).
/// Vale 24 horas.
/// </summary>
public class ClaveIdempotencia
{
    public Guid Clave { get; set; }
    public Guid UsuarioId { get; set; }

    /// <summary>Método y ruta, por ejemplo <c>POST /api/lotes</c>.</summary>
    public string Ruta { get; set; } = string.Empty;

    /// <summary>SHA-256 del cuerpo, en hexadecimal.</summary>
    public string HashCuerpo { get; set; } = string.Empty;
    public short EstadoHttp { get; set; }

    /// <summary>Cuerpo JSON de la respuesta guardada; null si no tenía cuerpo.</summary>
    public string? Respuesta { get; set; }
    public DateTime CreadaEn { get; set; }
}
