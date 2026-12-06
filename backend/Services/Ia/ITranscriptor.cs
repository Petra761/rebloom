using Rebloom.Api.Models;

namespace Rebloom.Api.Services.Ia;

/// <summary>Texto que devolvió el transcriptor y el modelo que lo produjo.</summary>
public record ResultadoTranscripcion(string Texto, string Modelo);

/// <summary>
/// Convierte una grabación en texto. Igual que el clasificador, cada implementación se registra
/// en <c>Program.cs</c> con una clave y se elige con <c>IA_PROVEEDOR</c>.
/// </summary>
/// <remarks>
/// Debe respetar el <see cref="CancellationToken"/> y lanzar <see cref="IaNoDisponibleException"/>
/// si el proveedor no puede responder. El audio ya llega validado (formato, tamaño e idioma).
/// </remarks>
public interface ITranscriptor
{
    Task<ResultadoTranscripcion> TranscribirAsync(
        byte[] audio,
        string nombreArchivo,
        Idioma idioma,
        CancellationToken cancelacion
    );
}
