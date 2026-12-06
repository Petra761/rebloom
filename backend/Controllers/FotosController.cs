using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rebloom.Api.Dtos;
using Rebloom.Api.Infraestructura;
using Rebloom.Api.Services;

namespace Rebloom.Api.Controllers;

/// <summary>Fotos de los lotes: se suben antes de publicar y se sirven como JPEG.</summary>
[ApiController]
[Route("api/lotes/fotos")]
public class FotosController(IFotoService servicio) : ControllerBase
{
    /// <summary>Algo más que 2 MB, para que una foto grande llegue al servicio y reciba 413 con código.</summary>
    private const long LimiteCuerpo = 3 * 1024 * 1024;

    [HttpPost]
    [Authorize(Policy = Politicas.SoloGenerador)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(LimiteCuerpo)]
    [RequestFormLimits(MultipartBodyLengthLimit = LimiteCuerpo)]
    [ProducesResponseType<FotoRecibidaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status413PayloadTooLarge)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status415UnsupportedMediaType)]
    public async Task<ActionResult<FotoRecibidaDto>> Subir(
        [FromForm] SubirFotoDto datos,
        CancellationToken cancelacion
    )
    {
        var usuarioId = Guid.Parse(User.FindFirst("sub")!.Value);
        var foto = await servicio.SubirAsync(usuarioId, datos, cancelacion);
        return Created($"/api/lotes/fotos/{foto.Id}", foto);
    }

    [HttpGet("{id:guid}")]
    [ResponseCache(Duration = 86400, Location = ResponseCacheLocation.Client)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "image/jpeg")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obtener(Guid id, CancellationToken cancelacion) =>
        File(await servicio.ObtenerContenidoAsync(id, cancelacion), "image/jpeg");
}
