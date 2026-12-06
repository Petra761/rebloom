using Rebloom.Api.Data;
using Rebloom.Api.Models;

namespace Rebloom.Api.Repositories;

public class ClasificacionRepository(AppDbContext db) : IClasificacionRepository
{
    public async Task AgregarAsync(ClasificacionIa clasificacion, CancellationToken cancelacion)
    {
        db.ClasificacionesIa.Add(clasificacion);
        await db.SaveChangesAsync(cancelacion);
    }
}
