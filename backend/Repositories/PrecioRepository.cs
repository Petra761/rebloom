using Microsoft.EntityFrameworkCore;
using Rebloom.Api.Data;
using Rebloom.Api.Models;

namespace Rebloom.Api.Repositories;

public class PrecioRepository(AppDbContext db) : IPrecioRepository
{
    public async Task<Dictionary<string, PrecioCentro>> MejoresVigentesAsync(
        IReadOnlyCollection<string> materiales,
        CancellationToken cancelacion
    )
    {
        if (materiales.Count == 0)
        {
            return [];
        }

        // Hay un solo precio vigente por centro y material: son pocas filas.
        var vigentes = await db
            .PreciosCentro.AsNoTracking()
            .Where(p => p.VigenteHasta == null && materiales.Contains(p.MaterialCodigo))
            .ToListAsync(cancelacion);
        return vigentes
            .GroupBy(p => p.MaterialCodigo)
            .ToDictionary(
                g => g.Key,
                g => g.OrderByDescending(p => p.PrecioPorKg).ThenBy(p => p.Id).First()
            );
    }

    public Task<PrecioCentro?> BuscarVigenteAsync(
        Guid centroId,
        string material,
        CancellationToken cancelacion
    ) =>
        db
            .PreciosCentro.AsNoTracking()
            .FirstOrDefaultAsync(
                p =>
                    p.CentroId == centroId
                    && p.MaterialCodigo == material
                    && p.VigenteHasta == null,
                cancelacion
            );
}
