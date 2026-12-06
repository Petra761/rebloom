using Rebloom.Api.Models;

namespace Rebloom.Api.Repositories;

/// <summary>Acceso a <c>usuarios</c>, con sus membresías y organizaciones.</summary>
public interface IUsuarioRepository
{
    /// <summary>Compara sin distinguir mayúsculas (la columna es <c>citext</c>).</summary>
    Task<bool> ExisteEmailAsync(string email, CancellationToken cancelacion);

    Task<Usuario?> BuscarPorEmailAsync(string email, CancellationToken cancelacion);

    Task<Usuario?> BuscarPorIdAsync(Guid id, CancellationToken cancelacion);

    /// <summary>
    /// Guarda el usuario y, si viene, su organización con la membresía, en un solo
    /// <c>SaveChanges</c>. Devuelve false si el email ya existe (choque del índice único).
    /// </summary>
    Task<bool> AgregarAsync(
        Usuario usuario,
        Organizacion? organizacion,
        CancellationToken cancelacion
    );

    Task GuardarCambiosAsync(CancellationToken cancelacion);
}
