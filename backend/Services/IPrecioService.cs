using Rebloom.Api.Dtos;

namespace Rebloom.Api.Services;

/// <summary>Tablero de precios y actualización del precio de mi centro.</summary>
public interface IPrecioService
{
    /// <summary>Precios vigentes, de mayor a menor, opcionalmente de un material.</summary>
    Task<IReadOnlyList<PrecioDto>> ListarAsync(string? material, CancellationToken cancelacion);

    /// <summary>
    /// Cierra el precio vigente del centro del usuario para el material y crea uno nuevo.
    /// El material debe ser comerciable.
    /// </summary>
    Task<PrecioDto> ActualizarAsync(
        Guid usuarioId,
        string material,
        ActualizarPrecioDto datos,
        CancellationToken cancelacion
    );
}
