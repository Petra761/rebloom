using Rebloom.Api.Models;

namespace Rebloom.Api.Repositories;

/// <summary>Acceso a <c>fotos</c>.</summary>
public interface IFotoRepository
{
    Task<Foto?> BuscarAsync(Guid id, CancellationToken cancelacion);

    /// <summary>Guarda la foto. Devuelve false si ya existe una con ese id (choque de clave primaria).</summary>
    Task<bool> AgregarAsync(Foto foto, CancellationToken cancelacion);
}
