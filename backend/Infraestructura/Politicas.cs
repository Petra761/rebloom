namespace Rebloom.Api.Infraestructura;

/// <summary>
/// Políticas de autorización por rol. Uso: <c>[Authorize(Policy = Politicas.SoloGenerador)]</c>.
/// Sin atributo, todo endpoint pide token; los públicos llevan <c>[AllowAnonymous]</c>.
/// </summary>
public static class Politicas
{
    public const string SoloGenerador = nameof(SoloGenerador);
    public const string SoloReciclador = nameof(SoloReciclador);
    public const string SoloCentro = nameof(SoloCentro);
    public const string GeneradorOReciclador = nameof(GeneradorOReciclador);
}
