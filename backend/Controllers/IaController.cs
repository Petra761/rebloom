using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rebloom.Api.Dtos;
using Rebloom.Api.Infraestructura;
using Rebloom.Api.Services;

namespace Rebloom.Api.Controllers;

/// <summary>
/// Clasificación de materiales y transcripción de audio con IA. Sin IA disponible, el frontend
/// usa el formulario manual.
/// </summary>
[ApiController]
[Route("api/ia")]
public class IaController(IClasificacionService servicio, ITranscripcionService transcripciones)
    : ControllerBase
{
    /// <summary>Algo más que el máximo del servicio, para que un audio grande reciba 413 con código.</summary>
    private const long LimiteCuerpoAudio = TranscripcionService.BytesMaximos + 1024 * 1024;

    [HttpPost("clasificaciones")]
    [Authorize(Policy = Politicas.SoloGenerador)]
    [ProducesResponseType<ClasificacionDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<ClasificacionDto>> Clasificar(
        SolicitudClasificacionDto datos,
        CancellationToken cancelacion
    )
    {
        var usuarioId = Guid.Parse(User.FindFirst("sub")!.Value);
        var clasificacion = await servicio.ClasificarAsync(usuarioId, datos, cancelacion);
        return StatusCode(StatusCodes.Status201Created, clasificacion);
    }

    [HttpPost("transcripciones")]
    [Authorize(Policy = Politicas.SoloGenerador)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(LimiteCuerpoAudio)]
    [RequestFormLimits(MultipartBodyLengthLimit = LimiteCuerpoAudio)]
    [ProducesResponseType<TranscripcionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status413PayloadTooLarge)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<TranscripcionDto>> Transcribir(
        [FromForm] SolicitudTranscripcionDto datos,
        CancellationToken cancelacion
    ) => Ok(await transcripciones.TranscribirAsync(datos, cancelacion));
}
