using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Rebloom.Tests.BaseDatos;

/// <summary>
/// Endpoint solo de pruebas: cada ejecución devuelve un id nuevo, así se nota si la
/// idempotencia repitió la operación o devolvió la respuesta guardada.
/// </summary>
[ApiController]
[Route("api/pruebas/eco")]
public class EcoController : ControllerBase
{
    public static int Ejecuciones;

    public record EcoDto(string Texto);

    [HttpPost]
    public IActionResult Json(EcoDto dto)
    {
        Interlocked.Increment(ref Ejecuciones);
        return StatusCode(201, new { id = Guid.NewGuid(), texto = dto.Texto });
    }

    [HttpPost("formulario")]
    public IActionResult Formulario([FromForm] string texto, IFormFile archivo)
    {
        Interlocked.Increment(ref Ejecuciones);
        return StatusCode(
            201,
            new
            {
                id = Guid.NewGuid(),
                texto,
                bytes = archivo.Length,
            }
        );
    }
}
