using Rebloom.Api.Dtos;
using Rebloom.Api.Infraestructura;
using Rebloom.Api.Services.Ia;

namespace Rebloom.Api.Services;

public class TranscripcionService(
    IServiceProvider proveedores,
    IaOpciones opciones,
    TimeProvider reloj,
    ILogger<TranscripcionService> logger
) : ITranscripcionService
{
    /// <summary>Unos 5 minutos de voz en webm; Groq acepta hasta 25 MB.</summary>
    public const long BytesMaximos = 10 * 1024 * 1024;

    public async Task<TranscripcionDto> TranscribirAsync(
        SolicitudTranscripcionDto datos,
        CancellationToken cancelacion
    )
    {
        var archivo = datos.Audio;
        var idioma = Idiomas.AIdioma(datos.Idioma);
        var campos = new List<string>();
        if (archivo is null || archivo.Length == 0 || !FormatosAudio.EsSoportado(archivo.FileName))
        {
            campos.Add("audio");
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
        if (archivo!.Length > BytesMaximos)
        {
            throw new ErrorDeNegocio(
                CodigosError.AudioMuyGrande,
                StatusCodes.Status413PayloadTooLarge
            );
        }

        byte[] audio;
        using (var memoria = new MemoryStream((int)archivo.Length))
        {
            await archivo.CopyToAsync(memoria, cancelacion);
            audio = memoria.ToArray();
        }

        var resultado = await LlamarTranscriptorAsync(
            audio,
            archivo.FileName,
            idioma!.Value,
            cancelacion
        );
        return new TranscripcionDto(
            resultado.Texto,
            Idiomas.DeIdioma(idioma.Value),
            resultado.Modelo
        );
    }

    /// <summary>
    /// Mismo criterio que la clasificación: sin proveedor, con tiempo agotado o si el proveedor
    /// avisa que no puede, responde <c>503 ia_no_disponible</c>.
    /// </summary>
    private async Task<ResultadoTranscripcion> LlamarTranscriptorAsync(
        byte[] audio,
        string nombreArchivo,
        Models.Idioma idioma,
        CancellationToken cancelacion
    )
    {
        var transcriptor = string.IsNullOrEmpty(opciones.Proveedor)
            ? null
            : proveedores.GetKeyedService<ITranscriptor>(opciones.Proveedor);
        if (transcriptor is null)
        {
            logger.LogWarning(
                "No hay transcriptor para IA_PROVEEDOR='{Proveedor}'",
                opciones.Proveedor
            );
            throw IaNoDisponible();
        }

        using var limite = CancellationTokenSource.CreateLinkedTokenSource(cancelacion);
        limite.CancelAfter(opciones.TiempoLimite);
        try
        {
            return await transcriptor
                .TranscribirAsync(audio, nombreArchivo, idioma, limite.Token)
                .WaitAsync(opciones.TiempoLimite, reloj, cancelacion);
        }
        catch (IaNoDisponibleException ex)
        {
            logger.LogWarning(ex, "La transcripción no está disponible");
            throw IaNoDisponible();
        }
        catch (Exception ex)
            when (ex is TimeoutException
                || (ex is OperationCanceledException && !cancelacion.IsCancellationRequested)
            )
        {
            logger.LogWarning(
                "La transcripción superó el tiempo límite de {Limite}",
                opciones.TiempoLimite
            );
            throw IaNoDisponible();
        }
    }

    private static ErrorDeNegocio IaNoDisponible() =>
        new(CodigosError.IaNoDisponible, StatusCodes.Status503ServiceUnavailable);
}
