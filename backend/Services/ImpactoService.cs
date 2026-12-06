using Rebloom.Api.Dtos;
using Rebloom.Api.Repositories;

namespace Rebloom.Api.Services;

public class ImpactoService(IImpactoRepository impacto, TimeProvider reloj) : IImpactoService
{
    public async Task<ImpactoDto> CalcularAsync(CancellationToken cancelacion)
    {
        var t = await impacto.CalcularAsync(cancelacion);
        return new ImpactoDto(
            t.LotesPublicados,
            t.LotesReservados,
            t.LotesRecogidos,
            t.KgPublicados,
            t.KgRecogidos,
            t.KgAceptados,
            t.KgRechazados,
            t.ValorReferencialBs,
            t.IncluyeDatosDemo,
            reloj.GetUtcNow().UtcDateTime
        );
    }
}
