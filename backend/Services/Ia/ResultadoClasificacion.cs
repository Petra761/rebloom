using Rebloom.Api.Models;

namespace Rebloom.Api.Services.Ia;

/// <summary>
/// Propuesta del clasificador, interna (no es el DTO). El servicio la valida antes de guardarla:
/// el material debe existir en el catálogo, se fuerza <c>UNKNOWN</c> si el resultado no es OK
/// y una confianza fuera de 0 a 1 se descarta.
/// </summary>
/// <param name="Material">Código del catálogo: PET, CARDBOARD, MIXED, CONTAMINATED o UNKNOWN.</param>
/// <param name="Confianza">De 0 a 1; null si el proveedor no la da.</param>
/// <param name="Modelo">Proveedor y modelo usado, por ejemplo <c>proveedor/modelo</c>.</param>
/// <param name="RespuestaCruda">Respuesta del proveedor, para auditar. Mejor si es JSON.</param>
public record ResultadoClasificacion(
    ResultadoIa Resultado,
    string Material,
    Contaminacion? Contaminacion,
    decimal? Confianza,
    string? EstadoVisual,
    IReadOnlyList<string> Observaciones,
    string? Recomendacion,
    string Modelo,
    string? RespuestaCruda
);
