using Microsoft.AspNetCore.Mvc;
using Rebloom.Api.Dtos;
using Rebloom.Api.Services;

namespace Rebloom.Api.Controllers;

/// <summary>Impacto de todas las operaciones: conteos y kg por separado.</summary>
[ApiController]
[Route("api/impacto")]
public class ImpactoController(IImpactoService servicio) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<ImpactoDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ImpactoDto>> Obtener(CancellationToken cancelacion) =>
        Ok(await servicio.CalcularAsync(cancelacion));
}
