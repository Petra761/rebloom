using Microsoft.EntityFrameworkCore;
using Rebloom.Api.Data;

namespace Rebloom.Api.Repositories;

public class MaterialRepository(AppDbContext db) : IMaterialRepository
{
    public Task<bool> ExisteAsync(string codigo, CancellationToken cancelacion) =>
        db.Materiales.AnyAsync(m => m.Codigo == codigo && m.Activo, cancelacion);

    public Task<bool> EsComerciableAsync(string codigo, CancellationToken cancelacion) =>
        db.Materiales.AnyAsync(m => m.Codigo == codigo && m.Activo && m.EsComerciable, cancelacion);
}
