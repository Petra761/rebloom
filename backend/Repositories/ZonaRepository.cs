using Microsoft.EntityFrameworkCore;
using Rebloom.Api.Data;
using Rebloom.Api.Models;

namespace Rebloom.Api.Repositories;

public class ZonaRepository(AppDbContext db) : IZonaRepository
{
    public Task<Zona?> BuscarActivaPorNombreAsync(string nombre, CancellationToken cancelacion)
    {
        var buscado = nombre.Trim().ToLower();
        return db
            .Zonas.Where(z => z.Activa && z.Nombre.ToLower() == buscado)
            .OrderBy(z => z.Id)
            .FirstOrDefaultAsync(cancelacion);
    }
}
