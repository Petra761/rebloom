using Rebloom.Api.Models;
using Rebloom.Api.Repositories;

namespace Rebloom.Api.Services;

public class IdempotenciaService(IClaveIdempotenciaRepository repositorio, TimeProvider reloj)
    : IIdempotenciaService
{
    public static readonly TimeSpan Vigencia = TimeSpan.FromHours(24);

    public async Task<ClaveIdempotencia?> BuscarVigenteAsync(
        Guid clave,
        Guid usuarioId,
        CancellationToken cancelacion
    )
    {
        var guardada = await repositorio.BuscarAsync(clave, usuarioId, cancelacion);
        if (guardada is null)
        {
            return null;
        }
        if (guardada.CreadaEn < reloj.GetUtcNow().UtcDateTime - Vigencia)
        {
            await repositorio.BorrarAsync(guardada, cancelacion);
            return null;
        }
        return guardada;
    }

    public bool EsMismaOperacion(ClaveIdempotencia guardada, string ruta, string hashCuerpo) =>
        guardada.Ruta == ruta && guardada.HashCuerpo == hashCuerpo;

    public async Task GuardarAsync(
        Guid clave,
        Guid usuarioId,
        string ruta,
        string hashCuerpo,
        int estadoHttp,
        string? respuesta,
        CancellationToken cancelacion
    )
    {
        if (estadoHttp is < 200 or > 299)
        {
            return;
        }
        await repositorio.AgregarAsync(
            new ClaveIdempotencia
            {
                Clave = clave,
                UsuarioId = usuarioId,
                Ruta = ruta,
                HashCuerpo = hashCuerpo,
                EstadoHttp = (short)estadoHttp,
                Respuesta = string.IsNullOrEmpty(respuesta) ? null : respuesta,
                CreadaEn = reloj.GetUtcNow().UtcDateTime,
            },
            cancelacion
        );
    }
}
