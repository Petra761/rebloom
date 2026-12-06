using Microsoft.EntityFrameworkCore;
using Npgsql;
using Rebloom.Api.Data;
using Rebloom.Api.Models;

namespace Rebloom.Api.Repositories;

public class UsuarioRepository(AppDbContext db) : IUsuarioRepository
{
    public Task<bool> ExisteEmailAsync(string email, CancellationToken cancelacion) =>
        db.Usuarios.AnyAsync(u => u.Email == email, cancelacion);

    public Task<Usuario?> BuscarPorEmailAsync(string email, CancellationToken cancelacion) =>
        ConMembresias().FirstOrDefaultAsync(u => u.Email == email, cancelacion);

    public Task<Usuario?> BuscarPorIdAsync(Guid id, CancellationToken cancelacion) =>
        ConMembresias().FirstOrDefaultAsync(u => u.Id == id, cancelacion);

    public async Task<bool> AgregarAsync(
        Usuario usuario,
        Organizacion? organizacion,
        CancellationToken cancelacion
    )
    {
        db.Usuarios.Add(usuario);
        if (organizacion is not null)
        {
            db.Organizaciones.Add(organizacion);
        }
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
            db.ChangeTracker.Clear();
            return false;
        }
    }

    public Task GuardarCambiosAsync(CancellationToken cancelacion) =>
        db.SaveChangesAsync(cancelacion);

    private IQueryable<Usuario> ConMembresias() =>
        db.Usuarios.Include(u => u.Membresias).ThenInclude(m => m.Organizacion);
}
