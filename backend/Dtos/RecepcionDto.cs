namespace Rebloom.Api.Dtos;

/// <summary>Recepción de un lote en un centro. <c>KgRechazados</c> lo calcula el backend.</summary>
public record RecepcionDto(
    Guid Id,
    Guid LoteId,
    Guid CentroId,
    decimal KgRecibidos,
    decimal KgAceptados,
    decimal KgRechazados,
    string? MotivoRechazo,
    decimal? PrecioPorKgAplicado,
    DateTime CreadaEn
);
