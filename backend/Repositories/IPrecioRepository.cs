using Rebloom.Api.Models;

namespace Rebloom.Api.Repositories;

/// <summary>Acceso a <c>precios_centro</c>.</summary>
public interface IPrecioRepository
{
    /// <summary>
    /// El precio vigente más alto de cada material pedido. Un material sin precio vigente
    /// no aparece en el diccionario.
    /// </summary>
    Task<Dictionary<string, PrecioCentro>> MejoresVigentesAsync(
        IReadOnlyCollection<string> materiales,
        CancellationToken cancelacion
    );

    /// <summary>El precio vigente de un centro para un material, o null si no tiene.</summary>
    Task<PrecioCentro?> BuscarVigenteAsync(
        Guid centroId,
        string material,
        CancellationToken cancelacion
    );

    /// <summary>Precios vigentes con su centro, de mayor a menor precio. Sin seguimiento.</summary>
    Task<List<PrecioCentro>> ListarVigentesAsync(
        string? material,
        int maximo,
        CancellationToken cancelacion
    );

    /// <summary>
    /// En una transacción, cierra el precio vigente del mismo centro y material
    /// (<c>vigente_hasta = ahora</c>) e inserta <paramref name="nuevo"/>. Devuelve false si otra
    /// petición dejó otro precio vigente a la vez (índice <c>uq_precio_vigente</c>).
    /// </summary>
    Task<bool> ReemplazarVigenteAsync(
        PrecioCentro nuevo,
        DateTime ahora,
        CancellationToken cancelacion
    );
}
