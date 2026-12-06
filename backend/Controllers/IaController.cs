using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rebloom.Api.Dtos;
using Rebloom.Api.Infraestructura;
using Rebloom.Api.Services;

namespace Rebloom.Api.Controllers;

/// <summary>Clasificación de materiales con IA. Sin IA disponible, el frontend usa el formulario manual.</summary>
[ApiController]
[Route("api/ia")]
public class IaController(IClasificacionService servicio) : ControllerBase
{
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
}
