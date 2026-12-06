using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rebloom.Api.Dtos;
using Rebloom.Api.Infraestructura;
using Rebloom.Api.Services;

namespace Rebloom.Api.Controllers;

/// <summary>Recogida y entrega (reciclador) y recepción (centro de acopio) de un lote.</summary>
[ApiController]
[Route("api/lotes/{loteId:guid}")]
public class OperacionLoteController(IOperacionLoteService servicio) : ControllerBase
{
    [HttpPost("recogida")]
    [Authorize(Policy = Politicas.SoloReciclador)]
    [ProducesResponseType<LoteDetalleDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoteDetalleDto>> Recoger(
        Guid loteId,
        RegistrarRecogidaDto datos,
        CancellationToken cancelacion
    ) => Ok(await servicio.RecogerAsync(loteId, UsuarioId, datos, cancelacion));

    [HttpPost("entrega")]
    [Authorize(Policy = Politicas.SoloReciclador)]
    [ProducesResponseType<LoteDetalleDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoteDetalleDto>> Entregar(
        Guid loteId,
        RegistrarEntregaDto datos,
        CancellationToken cancelacion
    ) => Ok(await servicio.EntregarAsync(loteId, UsuarioId, datos, cancelacion));

    [HttpPost("recepcion")]
    [Authorize(Policy = Politicas.SoloCentro)]
    [ProducesResponseType<RecepcionDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RecepcionDto>> Recibir(
        Guid loteId,
        RegistrarRecepcionDto datos,
        CancellationToken cancelacion
    )
    {
        var recepcion = await servicio.RecibirAsync(loteId, UsuarioId, datos, cancelacion);
        return Created($"/api/lotes/{loteId}", recepcion);
    }

    private Guid UsuarioId => Guid.Parse(User.FindFirst("sub")!.Value);
}
