namespace Rebloom.Api.Services.Lotes;

/// <summary>
/// Redondea coordenadas a una cuadrícula de unos 200 m (0,002°) para la ubicación pública
/// del lote. La API la devuelve siempre con <see cref="RadioMetros"/>.
/// </summary>
public static class UbicacionAproximada
{
    public const decimal PasoGrados = 0.002m;
    public const int RadioMetros = 300;

    public static decimal Redondear(decimal coordenada) =>
        Math.Round(coordenada / PasoGrados, MidpointRounding.AwayFromZero) * PasoGrados;
}
