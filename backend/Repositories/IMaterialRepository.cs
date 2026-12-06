namespace Rebloom.Api.Repositories;

/// <summary>Acceso a <c>materiales</c> (catálogo cerrado).</summary>
public interface IMaterialRepository
{
    /// <summary>True si el código existe en el catálogo y está activo.</summary>
    Task<bool> ExisteAsync(string codigo, CancellationToken cancelacion);

    /// <summary>True si el material existe, está activo y se puede vender (tiene precio).</summary>
    Task<bool> EsComerciableAsync(string codigo, CancellationToken cancelacion);
}
