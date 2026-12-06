using Rebloom.Api.Models;
using Rebloom.Api.Repositories;

namespace Rebloom.Api.Services.Lotes;

public class VencimientoReservas(
    ILoteRepository lotes,
    TimeProvider reloj,
    ILogger<VencimientoReservas> logger
) : IVencimientoReservas
{
    /// <summary>Si otra petición cambió un lote a la vez, se vuelve a leer y se intenta de nuevo.</summary>
    private const int Intentos = 3;

    public async Task VencerAsync(Guid? loteId, CancellationToken cancelacion)
    {
        for (var intento = 1; intento <= Intentos; intento++)
        {
            var ahora = reloj.GetUtcNow().UtcDateTime;
            var vencidos = await lotes.ListarConReservaVencidaAsync(ahora, loteId, cancelacion);
            if (vencidos.Count == 0)
            {
                return;
            }

            foreach (var lote in vencidos)
            {
                foreach (var reserva in lote.Reservas)
                {
                    reserva.Estado = EstadoReserva.Expired;
                    reserva.FinalizadaEn = ahora;
                }
                if (TransicionesLote.EsPosible(lote.Estado, AccionLote.LiberarReserva))
                {
                    lotes.AgregarHistorial(
                        TransicionesLote.Aplicar(
                            lote,
                            AccionLote.LiberarReserva,
                            null,
                            OrigenCambio.Sistema,
                            ahora,
                            "Reserva vencida"
                        )
                    );
                }
                else
                {
                    logger.LogWarning(
                        "El lote {Lote} tenía una reserva CONFIRMED pero estaba en {Estado}",
                        lote.Id,
                        lote.Estado
                    );
                }
            }

            if (await lotes.GuardarCambiosAsync(cancelacion))
            {
                return;
            }
        }
        logger.LogWarning("No se pudieron vencer las reservas tras {Intentos} intentos", Intentos);
    }
}
