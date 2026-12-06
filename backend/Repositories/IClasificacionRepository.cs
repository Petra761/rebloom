using Rebloom.Api.Models;

namespace Rebloom.Api.Repositories;

/// <summary>Acceso a <c>clasificaciones_ia</c>.</summary>
public interface IClasificacionRepository
{
    Task AgregarAsync(ClasificacionIa clasificacion, CancellationToken cancelacion);

    /// <summary>Con seguimiento: al publicar el lote se guarda la decisión de la persona.</summary>
    Task<ClasificacionIa?> BuscarAsync(Guid id, CancellationToken cancelacion);
}
