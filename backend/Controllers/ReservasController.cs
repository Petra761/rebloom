using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rebloom.Api.Dtos;
using Rebloom.Api.Infraestructura;
using Rebloom.Api.Services;

namespace Rebloom.Api.Controllers;

/// <summary>Reservar y cancelar la reserva de un lote. Solo recicladores.</summary>
[ApiController]
[Route("api/lotes/{loteId:guid}/reservas")]
[Authorize(Policy = Politicas.SoloReciclador)]
public class ReservasController(IReservaService servicio) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<ReservaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReservaDto>> Reservar(Guid loteId, CancellationToken cancelacion)
    {
        var reserva = await servicio.ReservarAsync(loteId, UsuarioId, cancelacion);
        return Created($"/api/lotes/{loteId}", reserva);
    }

    [HttpDelete("actual")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancelar(Guid loteId, CancellationToken cancelacion)
    {
        await servicio.CancelarAsync(loteId, UsuarioId, cancelacion);
        return NoContent();
    }

    private Guid UsuarioId => Guid.Parse(User.FindFirst("sub")!.Value);
}
