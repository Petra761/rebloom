using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rebloom.Api.Dtos;
using Rebloom.Api.Infraestructura;
using Rebloom.Api.Models;
using Rebloom.Api.Services;

namespace Rebloom.Api.Controllers;

/// <summary>Publicar, buscar, ver y retirar lotes. La ubicación exacta nunca sale en los listados.</summary>
[ApiController]
[Route("api/lotes")]
public class LotesController(ILoteService servicio) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = Politicas.SoloGenerador)]
    [ProducesResponseType<LoteDetalleDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoteDetalleDto>> Crear(
        CrearLoteDto datos,
        CancellationToken cancelacion
    )
    {
        var lote = await servicio.CrearAsync(UsuarioId, datos, cancelacion);
        return Created($"/api/lotes/{lote.Id}", lote);
    }

    [HttpGet]
    [Authorize(Policy = Politicas.SoloReciclador)]
    [ProducesResponseType<IReadOnlyList<LoteResumenDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<LoteResumenDto>>> Listar(
        [FromQuery] FiltroLotesDto filtro,
        CancellationToken cancelacion
    ) => Ok(await servicio.ListarDisponiblesAsync(filtro, cancelacion));

    [HttpGet("mios")]
    [Authorize(Policy = Politicas.GeneradorOReciclador)]
    [ProducesResponseType<IReadOnlyList<LoteResumenDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LoteResumenDto>>> Mios(
        CancellationToken cancelacion
    ) => Ok(await servicio.ListarMiosAsync(UsuarioId, Rol, cancelacion));

    [HttpGet("{id:guid}")]
    [ProducesResponseType<LoteDetalleDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LoteDetalleDto>> Obtener(
        Guid id,
        CancellationToken cancelacion
    ) => Ok(await servicio.ObtenerAsync(id, UsuarioId, Rol, cancelacion));

    [HttpPost("{id:guid}/cierre")]
    [Authorize(Policy = Politicas.SoloGenerador)]
    [ProducesResponseType<LoteDetalleDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoteDetalleDto>> Cerrar(
        Guid id,
        CancellationToken cancelacion
    ) => Ok(await servicio.CerrarAsync(id, UsuarioId, cancelacion));

    private Guid UsuarioId => Guid.Parse(User.FindFirst("sub")!.Value);

    private RolUsuario? Rol => Roles.ARol(User.FindFirst("rol")?.Value);
}
