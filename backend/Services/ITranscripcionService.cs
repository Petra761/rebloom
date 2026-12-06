using Rebloom.Api.Dtos;

namespace Rebloom.Api.Services;

/// <summary>Transcripción de audio con IA, para dictar la descripción del lote.</summary>
public interface ITranscripcionService
{
    /// <summary>
    /// Valida el audio y el idioma, y llama al transcriptor con tiempo límite. No guarda el audio.
    /// Sin IA disponible lanza <c>503 ia_no_disponible</c>.
    /// </summary>
    Task<TranscripcionDto> TranscribirAsync(
        SolicitudTranscripcionDto datos,
        CancellationToken cancelacion
    );
}
