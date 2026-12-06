namespace Rebloom.Api.Dtos;

/// <summary>
/// Impacto de todas las operaciones. Los kg publicados, recogidos y aceptados son métricas
/// distintas y no se mezclan; los aceptados son el indicador principal.
/// </summary>
public record ImpactoDto(
    int LotesPublicados,
    int LotesReservados,
    int LotesRecogidos,
    decimal KgPublicados,
    decimal KgRecogidos,
    decimal KgAceptados,
    decimal KgRechazados,
    decimal ValorReferencialBs,
    bool IncluyeDatosDemo,
    DateTime CalculadoEn
);
