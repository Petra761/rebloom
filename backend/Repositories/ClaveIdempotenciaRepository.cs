using Microsoft.EntityFrameworkCore;
using Npgsql;
using Rebloom.Api.Data;
using Rebloom.Api.Models;

namespace Rebloom.Api.Repositories;

public class ClaveIdempotenciaRepository(AppDbContext db) : IClaveIdempotenciaRepository
{
    public Task<ClaveIdempotencia?> BuscarAsync(
        Guid clave,
        Guid usuarioId,
        CancellationToken cancelacion
    ) =>
        db.ClavesIdempotencia.FirstOrDefaultAsync(
            c => c.Clave == clave && c.UsuarioId == usuarioId,
            cancelacion
        );

    public async Task<bool> AgregarAsync(ClaveIdempotencia registro, CancellationToken cancelacion)
    {
        db.ClavesIdempotencia.Add(registro);
        try
        {
            await db.SaveChangesAsync(cancelacion);
            return true;
        }
        catch (DbUpdateException ex)
            when (ex.InnerException
                    is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation }
            )
        {
            db.Entry(registro).State = EntityState.Detached;
            return false;
        }
    }

    public async Task BorrarAsync(ClaveIdempotencia registro, CancellationToken cancelacion)
    {
        db.ClavesIdempotencia.Remove(registro);
        await db.SaveChangesAsync(cancelacion);
    }
}
