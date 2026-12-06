using Microsoft.EntityFrameworkCore;
using Npgsql;
using Rebloom.Api.Data;
using Rebloom.Api.Models;

namespace Rebloom.Api.Repositories;

public class PrecioRepository(AppDbContext db) : IPrecioRepository
{
    private const string IndicePrecioVigente = "uq_precio_vigente";

    public Task<List<PrecioCentro>> ListarVigentesAsync(
        string? material,
        int maximo,
        CancellationToken cancelacion
    )
    {
        var consulta = db
            .PreciosCentro.AsNoTracking()
            .Include(p => p.Centro)
            .Where(p => p.VigenteHasta == null);
        if (material is not null)
        {
            consulta = consulta.Where(p => p.MaterialCodigo == material);
        }
        return consulta
            .OrderByDescending(p => p.PrecioPorKg)
            .ThenByDescending(p => p.CreadoEn)
            .Take(maximo)
            .ToListAsync(cancelacion);
    }

    public async Task<bool> ReemplazarVigenteAsync(
        PrecioCentro nuevo,
        DateTime ahora,
        CancellationToken cancelacion
    )
    {
        // Dos sentencias en orden: primero se cierra el vigente y después se inserta el nuevo,
        // para no chocar con el índice único parcial dentro de la misma transacción.
        await using var transaccion = await db.Database.BeginTransactionAsync(cancelacion);
        try
        {
            await db
                .PreciosCentro.Where(p =>
                    p.CentroId == nuevo.CentroId
                    && p.MaterialCodigo == nuevo.MaterialCodigo
                    && p.VigenteHasta == null
                )
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.VigenteHasta, ahora), cancelacion);
            db.PreciosCentro.Add(nuevo);
            await db.SaveChangesAsync(cancelacion);
            await transaccion.CommitAsync(cancelacion);
            return true;
        }
        catch (DbUpdateException ex)
            when (ex.InnerException
                    is PostgresException
                    {
                        SqlState: PostgresErrorCodes.UniqueViolation,
                        ConstraintName: IndicePrecioVigente,
                    }
            )
        {
            await transaccion.RollbackAsync(cancelacion);
            db.ChangeTracker.Clear();
            return false;
        }
    }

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
