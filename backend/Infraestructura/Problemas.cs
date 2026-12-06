using Microsoft.AspNetCore.Mvc;

namespace Rebloom.Api.Infraestructura;

/// <summary>Crea y escribe ProblemDetails con el campo <c>codigo</c> del contrato.</summary>
public static class Problemas
{
    public static ProblemDetails Crear(int estado, string codigo, object? detalle = null)
    {
        var problema = new ProblemDetails { Status = estado, Title = codigo };
        problema.Extensions["codigo"] = codigo;
        if (detalle is not null)
        {
            problema.Extensions["detalle"] = detalle;
        }
        return problema;
    }

    public static async Task EscribirAsync(
        HttpContext contexto,
        int estado,
        string codigo,
        object? detalle = null
    )
    {
        contexto.Response.StatusCode = estado;
        var servicio = contexto.RequestServices.GetRequiredService<IProblemDetailsService>();
        await servicio.WriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = contexto,
                ProblemDetails = Crear(estado, codigo, detalle),
            }
        );
    }

    /// <summary>Código por defecto para respuestas de error sin cuerpo (401, 403, 404…).</summary>
    public static string CodigoPorEstado(int estado) =>
        estado switch
        {
            StatusCodes.Status401Unauthorized => CodigosError.NoAutenticado,
            StatusCodes.Status403Forbidden => CodigosError.SinPermiso,
            StatusCodes.Status404NotFound => CodigosError.NoEncontrado,
            StatusCodes.Status413PayloadTooLarge => CodigosError.FotoMuyGrande,
            StatusCodes.Status415UnsupportedMediaType => CodigosError.FormatoNoSoportado,
            >= 500 => CodigosError.ErrorInterno,
            _ => CodigosError.DatosInvalidos,
        };
}
