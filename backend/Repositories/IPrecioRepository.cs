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
}
