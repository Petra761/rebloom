using Microsoft.EntityFrameworkCore;
using Rebloom.Api.Data;

namespace Rebloom.Api.Repositories;

public class ImpactoRepository(AppDbContext db) : IImpactoRepository
{
    public async Task<TotalesImpacto> CalcularAsync(CancellationToken cancelacion)
    {
        var lotes = db.Lotes.AsNoTracking();
        var recogidas = db.Recogidas.AsNoTracking();
        var recibidas = db.Entregas.AsNoTracking().Where(e => e.RecibidoEn != null);

        return new TotalesImpacto(
            LotesPublicados: await lotes.CountAsync(cancelacion),
            LotesReservados: await lotes.CountAsync(l => l.Reservas.Any(), cancelacion),
            LotesRecogidos: await recogidas
                .Select(r => r.LoteId)
                .Distinct()
                .CountAsync(cancelacion),
            KgPublicados: await lotes.SumAsync(l => l.PesoDeclaradoKg, cancelacion) ?? 0,
            KgRecogidos: await recogidas.SumAsync(r => r.PesoRecogidoKg, cancelacion) ?? 0,
            KgAceptados: await recibidas.SumAsync(e => e.PesoAceptadoKg, cancelacion) ?? 0,
            KgRechazados: await recibidas.SumAsync(e => e.PesoRechazadoKg, cancelacion) ?? 0,
            ValorReferencialBs: await recibidas.SumAsync(e => e.ValorReferencialBob, cancelacion)
                ?? 0,
            IncluyeDatosDemo: await lotes.AnyAsync(l => l.EsDatoPrueba, cancelacion)
        );
    }
}
