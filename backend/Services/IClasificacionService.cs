using Rebloom.Api.Dtos;

namespace Rebloom.Api.Services;

/// <summary>Clasificación de materiales con IA, antes de publicar el lote.</summary>
public interface IClasificacionService
{
    /// <summary>
    /// Valida la entrada, llama al clasificador con tiempo límite, valida su salida y la guarda.
    /// Sin IA disponible lanza <c>503 ia_no_disponible</c> y no guarda nada.
    /// </summary>
    Task<ClasificacionDto> ClasificarAsync(
        Guid usuarioId,
        SolicitudClasificacionDto datos,
        CancellationToken cancelacion
    );
}
