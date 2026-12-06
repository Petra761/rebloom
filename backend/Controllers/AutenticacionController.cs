using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rebloom.Api.Dtos;
using Rebloom.Api.Services;

namespace Rebloom.Api.Controllers;

/// <summary>Registro, inicio de sesión y usuario actual.</summary>
[ApiController]
[Route("api/auth")]
public class AutenticacionController(IAutenticacionService servicio) : ControllerBase
{
    [HttpPost("registro")]
    [AllowAnonymous]
    [ProducesResponseType<SesionDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SesionDto>> Registrar(
        RegistroDto datos,
        CancellationToken cancelacion
    )
    {
        var sesion = await servicio.RegistrarAsync(datos, cancelacion);
        return Created("/api/auth/yo", sesion);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<SesionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<SesionDto>> IniciarSesion(
        LoginDto datos,
        CancellationToken cancelacion
    ) => Ok(await servicio.IniciarSesionAsync(datos, cancelacion));

    [HttpGet("yo")]
    [ProducesResponseType<UsuarioDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UsuarioDto>> ObtenerActual(CancellationToken cancelacion)
    {
        // Un sub que no es un Guid no corresponde a ningún usuario: el servicio responde 401.
        _ = Guid.TryParse(User.FindFirst("sub")?.Value, out var usuarioId);
        return Ok(await servicio.ObtenerActualAsync(usuarioId, cancelacion));
    }
}
