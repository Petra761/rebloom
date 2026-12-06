using System.Text;
using Rebloom.Api.Services;

namespace Rebloom.Api.Infraestructura;

/// <summary>
/// Idempotency-Key en todo POST y PUT con usuario (contrato, "Convenciones"). Un reintento
/// con la misma clave, ruta y cuerpo recibe la respuesta guardada sin repetir la operación.
/// </summary>
public class IdempotenciaMiddleware(
    RequestDelegate siguiente,
    ILogger<IdempotenciaMiddleware> logger
)
{
    public const string Encabezado = "Idempotency-Key";

    public async Task InvokeAsync(HttpContext contexto, IIdempotenciaService servicio)
    {
        var peticion = contexto.Request;
        var aplica =
            (HttpMethods.IsPost(peticion.Method) || HttpMethods.IsPut(peticion.Method))
            && Guid.TryParse(contexto.User.FindFirst("sub")?.Value, out _);
        if (!aplica)
        {
            await siguiente(contexto);
            return;
        }

        var usuarioId = Guid.Parse(contexto.User.FindFirst("sub")!.Value);
        if (!Guid.TryParse(peticion.Headers[Encabezado], out var clave))
        {
            await Problemas.EscribirAsync(
                contexto,
                StatusCodes.Status400BadRequest,
                CodigosError.DatosInvalidos,
                new { campos = new[] { Encabezado } }
            );
            return;
        }

        var cancelacion = contexto.RequestAborted;
        var ruta = $"{peticion.Method} {peticion.Path}";
        var hash = await CalcularHashAsync(peticion, cancelacion);

        var guardada = await servicio.BuscarVigenteAsync(clave, usuarioId, cancelacion);
        if (guardada is not null)
        {
            if (!servicio.EsMismaOperacion(guardada, ruta, hash))
            {
                await Problemas.EscribirAsync(
                    contexto,
                    StatusCodes.Status409Conflict,
                    CodigosError.ClaveEnUso
                );
                return;
            }
            contexto.Response.StatusCode = guardada.EstadoHttp;
            if (guardada.Respuesta is not null)
            {
                contexto.Response.ContentType = "application/json; charset=utf-8";
                await contexto.Response.WriteAsync(guardada.Respuesta, cancelacion);
            }
            return;
        }

        // Se captura la respuesta para guardarla antes de enviarla.
        var cuerpoOriginal = contexto.Response.Body;
        await using var captura = new MemoryStream();
        contexto.Response.Body = captura;
        try
        {
            await siguiente(contexto);
        }
        finally
        {
            contexto.Response.Body = cuerpoOriginal;
        }

        captura.Position = 0;
        var respuesta = Encoding.UTF8.GetString(captura.ToArray());
        try
        {
            await servicio.GuardarAsync(
                clave,
                usuarioId,
                ruta,
                hash,
                contexto.Response.StatusCode,
                respuesta,
                cancelacion
            );
        }
        catch (Exception ex)
        {
            // La operación ya se hizo: si no se puede guardar la clave, igual se responde.
            logger.LogWarning(ex, "No se pudo guardar la Idempotency-Key {Clave}", clave);
        }

        captura.Position = 0;
        await captura.CopyToAsync(cuerpoOriginal, cancelacion);
    }

    private static async Task<string> CalcularHashAsync(
        HttpRequest peticion,
        CancellationToken cancelacion
    )
    {
        if (peticion.HasFormContentType)
        {
            var formulario = await peticion.ReadFormAsync(cancelacion);
            return await HashCuerpo.DeFormularioAsync(formulario, cancelacion);
        }

        peticion.EnableBuffering();
        using var memoria = new MemoryStream();
        await peticion.Body.CopyToAsync(memoria, cancelacion);
        peticion.Body.Position = 0;
        return HashCuerpo.DeBytes(memoria.ToArray());
    }
}
