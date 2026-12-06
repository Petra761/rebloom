using Rebloom.Api.Models;

namespace Rebloom.Api.Repositories;

/// <summary>Acceso a <c>zonas</c>.</summary>
public interface IZonaRepository
{
    /// <summary>Zona activa con ese nombre, sin distinguir mayúsculas; null si no existe.</summary>
    Task<Zona?> BuscarActivaPorNombreAsync(string nombre, CancellationToken cancelacion);
}
