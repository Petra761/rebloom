using Microsoft.AspNetCore.Diagnostics;

namespace Rebloom.Api.Infraestructura;

/// <summary>
/// Convierte toda excepción en ProblemDetails con <c>codigo</c>. Así los controladores
/// no repiten manejo de errores: los servicios lanzan <see cref="ErrorDeNegocio"/>.
/// </summary>
public class ManejadorErrores(ILogger<ManejadorErrores> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext contexto,
        Exception excepcion,
        CancellationToken cancelacion
    )
    {
        if (excepcion is ErrorDeNegocio error)
        {
            await Problemas.EscribirAsync(contexto, error.Estado, error.Codigo, error.Detalle);
            return true;
        }

        // El cuerpo superó el límite del servidor (puede pasar al leer el formulario en el
        // middleware de idempotencia, antes de llegar al controlador).
        if (
            excepcion is BadHttpRequestException
            {
                StatusCode: StatusCodes.Status413PayloadTooLarge,
            }
        )
        {
            await Problemas.EscribirAsync(
                contexto,
                StatusCodes.Status413PayloadTooLarge,
                CodigosError.FotoMuyGrande
            );
            return true;
        }

        logger.LogError(excepcion, "Error no controlado en {Ruta}", contexto.Request.Path);
        await Problemas.EscribirAsync(
            contexto,
            StatusCodes.Status500InternalServerError,
            CodigosError.ErrorInterno
        );
        return true;
    }
}
