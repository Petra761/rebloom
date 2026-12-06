using Microsoft.EntityFrameworkCore;
using Npgsql;
using Rebloom.Api.Data;
using Rebloom.Api.Models;

namespace Rebloom.Api.Repositories;

public class FotoRepository(AppDbContext db) : IFotoRepository
{
    public Task<Foto?> BuscarAsync(Guid id, CancellationToken cancelacion) =>
        db.Fotos.AsNoTracking().FirstOrDefaultAsync(f => f.Id == id, cancelacion);

    public async Task<bool> AgregarAsync(Foto foto, CancellationToken cancelacion)
    {
        db.Fotos.Add(foto);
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
            db.Entry(foto).State = EntityState.Detached;
            return false;
        }
    }
}
