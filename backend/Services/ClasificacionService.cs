using System.Text.Json;
using Rebloom.Api.Dtos;
using Rebloom.Api.Infraestructura;
using Rebloom.Api.Models;
using Rebloom.Api.Repositories;
using Rebloom.Api.Services.Ia;

namespace Rebloom.Api.Services;

public class ClasificacionService(
    IServiceProvider proveedores,
    IaOpciones opciones,
    IFotoRepository fotos,
    IMaterialRepository materiales,
    IClasificacionRepository clasificaciones,
    TimeProvider reloj,
    ILogger<ClasificacionService> logger
) : IClasificacionService
{
    public const string MaterialDesconocido = "UNKNOWN";

    public async Task<ClasificacionDto> ClasificarAsync(
        Guid usuarioId,
        SolicitudClasificacionDto datos,
        CancellationToken cancelacion
    )
    {
        var descripcion = string.IsNullOrWhiteSpace(datos.Descripcion)
            ? null
            : datos.Descripcion.Trim();
        var idioma = Idiomas.AIdioma(datos.Idioma);
        var campos = new List<string>();
        if (datos.FotoId is null && descripcion is null)
        {
            campos.AddRange(["fotoId", "descripcion"]);
        }
        if (idioma is null)
        {
            campos.Add("idioma");
        }
        if (campos.Count > 0)
        {
            throw new ErrorDeNegocio(
                CodigosError.DatosInvalidos,
                StatusCodes.Status400BadRequest,
                new { campos }
            );
        }

        byte[]? contenidoFoto = null;
        if (datos.FotoId is { } fotoId)
        {
            // Una foto ajena se trata como inexistente, para no revelar que existe.
            var foto = await fotos.BuscarAsync(fotoId, cancelacion);
            if (foto is null || foto.Oculta || foto.UsuarioId != usuarioId)
            {
                throw new ErrorDeNegocio(CodigosError.NoEncontrado, StatusCodes.Status404NotFound);
            }
            contenidoFoto = foto.Contenido;
        }

        var entrada = new EntradaClasificacion(contenidoFoto, descripcion, idioma!.Value);
        var inicio = reloj.GetTimestamp();
        var resultado = await LlamarClasificadorAsync(entrada, cancelacion);
        var latencia = (int)reloj.GetElapsedTime(inicio).TotalMilliseconds;

        var clasificacion = await ValidarAsync(resultado, cancelacion);
        clasificacion.Id = Guid.NewGuid();
        clasificacion.SolicitadoPor = usuarioId;
        clasificacion.FotoId = datos.FotoId;
        clasificacion.TipoEntrada = contenidoFoto is null
            ? TipoEntradaIa.Texto
            : TipoEntradaIa.Foto;
        clasificacion.TextoEntrada = descripcion;
        clasificacion.IdiomaSolicitud = idioma.Value;
        clasificacion.LatenciaMs = latencia;

        await clasificaciones.AgregarAsync(clasificacion, cancelacion);
        return ADto(clasificacion);
    }

    /// <summary>
    /// Llama al clasificador elegido con <c>IA_PROVEEDOR</c>, con tiempo límite. Sin proveedor,
    /// con tiempo agotado o si el proveedor avisa que no puede, lanza <c>503 ia_no_disponible</c>.
    /// </summary>
    private async Task<ResultadoClasificacion> LlamarClasificadorAsync(
        EntradaClasificacion entrada,
        CancellationToken cancelacion
    )
    {
        var clasificador = string.IsNullOrEmpty(opciones.Proveedor)
            ? null
            : proveedores.GetKeyedService<IClasificadorMateriales>(opciones.Proveedor);
        if (clasificador is null)
        {
            logger.LogWarning(
                "No hay clasificador para IA_PROVEEDOR='{Proveedor}'",
                opciones.Proveedor
            );
            throw IaNoDisponible();
        }

        using var limite = CancellationTokenSource.CreateLinkedTokenSource(cancelacion);
        limite.CancelAfter(opciones.TiempoLimite);
        try
        {
            // WaitAsync corta también a un clasificador que no respete el token.
            return await clasificador
                .ClasificarAsync(entrada, limite.Token)
                .WaitAsync(opciones.TiempoLimite, reloj, cancelacion);
        }
        catch (IaNoDisponibleException ex)
        {
            logger.LogWarning(ex, "La IA no está disponible");
            throw IaNoDisponible();
        }
        catch (Exception ex)
            when (ex is TimeoutException
                || (ex is OperationCanceledException && !cancelacion.IsCancellationRequested)
            )
        {
            logger.LogWarning("La IA superó el tiempo límite de {Limite}", opciones.TiempoLimite);
            throw IaNoDisponible();
        }
    }

    /// <summary>
    /// Las reglas las decide el servicio, no el modelo. Una salida que no se puede corregir
    /// (sin modelo o con un material fuera del catálogo) se rechaza con 503.
    /// </summary>
    private async Task<ClasificacionIa> ValidarAsync(
        ResultadoClasificacion resultado,
        CancellationToken cancelacion
    )
    {
        var material =
            resultado.Resultado == ResultadoIa.Ok ? resultado.Material : MaterialDesconocido;
        if (
            string.IsNullOrWhiteSpace(resultado.Modelo)
            || string.IsNullOrWhiteSpace(material)
            || !await materiales.ExisteAsync(material, cancelacion)
        )
        {
            logger.LogWarning(
                "Salida de la IA rechazada: material '{Material}', modelo '{Modelo}'",
                resultado.Material,
                resultado.Modelo
            );
            throw IaNoDisponible();
        }

        return new ClasificacionIa
        {
            Resultado = resultado.Resultado,
            MaterialPropuesto = material,
            Contaminacion = resultado.Contaminacion,
            Confianza = resultado.Confianza is >= 0 and <= 1 ? resultado.Confianza : null,
            EstadoVisual = resultado.EstadoVisual,
            Observaciones = resultado.Observaciones?.ToList() ?? [],
            Recomendacion = resultado.Recomendacion,
            ProveedorModelo = resultado.Modelo.Trim(),
            RespuestaCruda = ComoJson(resultado.RespuestaCruda),
        };
    }

    /// <summary>La columna es jsonb: un texto que no es JSON se guarda como cadena JSON.</summary>
    private static string? ComoJson(string? crudo)
    {
        if (string.IsNullOrWhiteSpace(crudo))
        {
            return null;
        }
        try
        {
            using var _ = JsonDocument.Parse(crudo);
            return crudo;
        }
        catch (JsonException)
        {
            return JsonSerializer.Serialize(crudo);
        }
    }

    /// <summary>También lo usa el detalle del lote, para no repetir el mapeo.</summary>
    public static ClasificacionDto ADto(ClasificacionIa c) =>
        new(
            c.Id,
            c.FotoId,
            CodigosIa.DeResultado(c.Resultado),
            c.MaterialPropuesto,
            CodigosIa.DeContaminacion(c.Contaminacion),
            c.EstadoVisual,
            c.Confianza,
            c.Observaciones,
            c.Recomendacion,
            c.ProveedorModelo
        );

    private static ErrorDeNegocio IaNoDisponible() =>
        new(CodigosError.IaNoDisponible, StatusCodes.Status503ServiceUnavailable);
}
