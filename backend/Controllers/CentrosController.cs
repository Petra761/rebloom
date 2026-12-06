using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rebloom.Api.Dtos;
using Rebloom.Api.Infraestructura;
using Rebloom.Api.Services;

namespace Rebloom.Api.Controllers;

/// <summary>Centros de acopio, y el precio y las entregas del centro del usuario.</summary>
[ApiController]
[Route("api/centros")]
public class CentrosController(ICentroService centros, IPrecioService precios, ILoteService lotes)
    : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CentroDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CentroDto>>> Listar(
        CancellationToken cancelacion
    ) => Ok(await centros.ListarAsync(cancelacion));

    [HttpPut("mio/precios/{material}")]
    [Authorize(Policy = Politicas.SoloCentro)]
    [ProducesResponseType<PrecioDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PrecioDto>> ActualizarPrecio(
        string material,
        ActualizarPrecioDto datos,
        CancellationToken cancelacion
    ) => Ok(await precios.ActualizarAsync(UsuarioId, material, datos, cancelacion));

    [HttpGet("mio/entregas")]
    [Authorize(Policy = Politicas.SoloCentro)]
    [ProducesResponseType<IReadOnlyList<LoteResumenDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<LoteResumenDto>>> Entregas(
        CancellationToken cancelacion
    ) => Ok(await lotes.ListarEntregadosAMiCentroAsync(UsuarioId, cancelacion));

    private Guid UsuarioId => Guid.Parse(User.FindFirst("sub")!.Value);
}
