using Microsoft.AspNetCore.Mvc;
using Rebloom.Api.Dtos;
using Rebloom.Api.Services;

namespace Rebloom.Api.Controllers;

/// <summary>Tablero de precios vigentes de los centros.</summary>
[ApiController]
[Route("api/precios")]
public class PreciosController(IPrecioService servicio) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<PrecioDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<PrecioDto>>> Listar(
        [FromQuery] string? material,
        CancellationToken cancelacion
    ) => Ok(await servicio.ListarAsync(material, cancelacion));
}
