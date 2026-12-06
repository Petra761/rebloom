namespace Rebloom.Api.Services.Lotes;

/// <summary>
/// Distancias sobre la superficie terrestre. Se calculan siempre con la ubicación aproximada
/// del lote, para que la distancia no revele la exacta.
/// </summary>
public static class Distancia
{
    private const double RadioTierraKm = 6371.0;
    private const double KmPorGrado = 111.32;

    /// <summary>Distancia en km entre dos puntos (fórmula de Haversine).</summary>
    public static double Km(decimal lat1, decimal lng1, decimal lat2, decimal lng2)
    {
        var dLat = Radianes((double)(lat2 - lat1));
        var dLng = Radianes((double)(lng2 - lng1));
        var a =
            Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
            + Math.Cos(Radianes((double)lat1))
                * Math.Cos(Radianes((double)lat2))
                * Math.Sin(dLng / 2)
                * Math.Sin(dLng / 2);
        return RadioTierraKm * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }

    /// <summary>
    /// Caja de coordenadas que contiene el círculo de <paramref name="radioKm"/>, con un margen de
    /// una celda de la cuadrícula. Sirve para filtrar en SQL antes de calcular la distancia exacta.
    /// </summary>
    public static (decimal LatMin, decimal LatMax, decimal LngMin, decimal LngMax) Caja(
        decimal lat,
        decimal lng,
        double radioKm
    )
    {
        var margen = (double)UbicacionAproximada.PasoGrados;
        var dLat = radioKm / KmPorGrado + margen;
        var coseno = Math.Max(Math.Cos(Radianes((double)lat)), 0.01);
        var dLng = radioKm / (KmPorGrado * coseno) + margen;
        return (
            Math.Max((decimal)((double)lat - dLat), -90m),
            Math.Min((decimal)((double)lat + dLat), 90m),
            Math.Max((decimal)((double)lng - dLng), -180m),
            Math.Min((decimal)((double)lng + dLng), 180m)
        );
    }

    private static double Radianes(double grados) => grados * Math.PI / 180.0;
}
