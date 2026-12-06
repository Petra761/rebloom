using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rebloom.Api.Dtos;

namespace Rebloom.Api.Controllers;

/// <summary>Comprobación de que la API responde. Pública y sin acceso a la base.</summary>
[ApiController]
[Route("api/salud")]
[AllowAnonymous]
public class SaludController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<SaludDto>(StatusCodes.Status200OK)]
    public ActionResult<SaludDto> Obtener() => Ok(new SaludDto("ok"));
}
