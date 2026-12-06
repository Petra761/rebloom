using Rebloom.Api.Dtos;
using Rebloom.Api.Repositories;

namespace Rebloom.Api.Services;

public class CentroService(IOrganizacionRepository organizaciones) : ICentroService
{
    public async Task<IReadOnlyList<CentroDto>> ListarAsync(CancellationToken cancelacion)
    {
        var centros = await organizaciones.ListarCentrosAsync(LoteService.MaximoLista, cancelacion);
        return centros
            .Select(c => new CentroDto(
                c.Id,
                c.Nombre,
                c.Zona?.Nombre,
                c.Latitud is { } lat && c.Longitud is { } lng ? new UbicacionDto(lat, lng) : null,
                c.Verificada,
                c.EsDatoPrueba
            ))
            .ToList();
    }
}
