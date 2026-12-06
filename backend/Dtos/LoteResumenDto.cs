namespace Rebloom.Api.Dtos;

/// <summary>
/// Lote en los listados. Nunca lleva la ubicación exacta. <c>DistanciaKm</c> solo si se envió lat y lng.
/// </summary>
public record LoteResumenDto(
    Guid Id,
    string Estado,
    string Material,
    string Contaminacion,
    string FotoUrl,
    CantidadDto Cantidad,
    decimal? KgDeclarados,
    ValorEstimadoDto? ValorEstimado,
    UbicacionAproximadaDto UbicacionAproximada,
    double? DistanciaKm,
    DateTime PublicadoEn
);
