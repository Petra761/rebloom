using Rebloom.Api.Models;

namespace Rebloom.Api.Repositories;

/// <summary>Acceso a <c>clasificaciones_ia</c>.</summary>
public interface IClasificacionRepository
{
    Task AgregarAsync(ClasificacionIa clasificacion, CancellationToken cancelacion);
}
